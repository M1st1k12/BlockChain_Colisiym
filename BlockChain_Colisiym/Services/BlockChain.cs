using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using BlockChain_Colisiym.Models;

namespace BlockChain_Colisiym.Services
{
    public class BlockChain
    {
        private readonly object _stateLock = new();
        private readonly int _initialDifficulty;
        private readonly string _genesisHash;
        public readonly decimal _targetBlockTime = 2;
        public readonly int _adjustEveryNBlocks = 3;
        private readonly decimal _miningReward = 50; // Reward for mining a block
        private readonly int maxTransactionsPerBlock = 5; // Maximum number of transactions per block

        public event Action? StateChanged;

        public List<Block> Chain { get; set; }
        private readonly HashingService _hashingService;
        private readonly MiningService _miningService;
        private readonly BalanceService _balanceService;
        private readonly MerkleService _merkleService;
        public Mempool Mempool { get; private set; }
        private readonly TransactionService _transactionService;

        public int Difficulty { get; private set; } = 10;

        public BlockChain(int difficulty = 1)
        {
            Chain = new List<Block>();
            _hashingService = new HashingService();
            _initialDifficulty = difficulty;
            Difficulty = difficulty;
            _miningService = new MiningService(_hashingService);
            _transactionService = new TransactionService();
            _merkleService = new MerkleService();
            Mempool = new Mempool(_transactionService);
            _balanceService = new BalanceService();
            AddGenesisBlock("Genesis Block");
            _genesisHash = Chain[0].Hash;
        }

        public string TargetPrefix { get; set; } = "alex";
        public BlockChain(string targetPrefix) : this()
        {
            TargetPrefix = targetPrefix;
        }

        public void AddGenesisBlock(string data = "Genesis Block")
        {
            var genesisBlock = new Block
            {
                Index = 0,
                Data = "Genesis Block",
                Transactions = new List<Transaction>(),
                PreviousHash = "0",
                TimeStamp = new DateTime(2026, 8, 11, 0, 0, 0, DateTimeKind.Utc),
                Author = "Colisiym",
                DifficultyMining = 1,
                MerkleRoot = _merkleService.ComputeMerkleRoot(new List<Transaction>())
            };
            _miningService.MineBlock(genesisBlock, 1);
            lock (_stateLock)
            {
                Chain.Add(genesisBlock);
            }
        }

        public bool MineBlock(
            string minerAddress,
            bool allowEmptyBlock = false,
            bool checkBalances = true,
            bool fairSelection = false,
            int? maxTransactionsOverride = null)
        {
            return MineNextBlockAsync(minerAddress, allowEmptyBlock, checkBalances, fairSelection, maxTransactionsOverride)
                .GetAwaiter().GetResult() != null;
        }

        public async Task<bool> MineBlockAsync(
            string minerAddress,
            bool allowEmptyBlock = true,
            bool checkBalances = true,
            bool fairSelection = false,
            int? maxTransactionsOverride = null)
        {
            return await MineNextBlockAsync(minerAddress, allowEmptyBlock, checkBalances, fairSelection, maxTransactionsOverride)
                .ConfigureAwait(false) != null;
        }

        public async Task<Block?> MineNextBlockAsync(
            string minerAddress,
            bool allowEmptyBlock = true,
            bool checkBalances = true,
            bool fairSelection = false,
            int? maxTransactionsOverride = null)
        {
            if (string.IsNullOrWhiteSpace(minerAddress))
            {
                Console.WriteLine("[ВІДХИЛЕНО] Не вказано адресу майнера.");
                return null;
            }

            minerAddress = minerAddress.Trim();
            Block block;
            lock (_stateLock)
            {
                int limit = maxTransactionsOverride ?? maxTransactionsPerBlock;
                var pending = fairSelection ? Mempool.PeekFairTransactions(limit) : Mempool.PeekTransactions(limit);
                if (pending.Count == 0 && !allowEmptyBlock)
                {
                    Console.WriteLine("No transactions to mine.");
                    return null;
                }

                pending.Insert(0, Transaction.CreateCoinbaseTransaction(minerAddress, _miningReward + pending.Sum(tx => tx.Fee)));
                block = CreateCandidate(pending, minerAddress, checkBalances);
            }

            await _miningService.MineBlockAsync(block, block.DifficultyMining).ConfigureAwait(false);
            return TryAppendMinedBlock(block) ? block : null;
        }

        public void AddBlock(List<Transaction> transactions, string author = "Colisiym", bool checkBalances = true)
        {
            AddBlockAsync(transactions, author, checkBalances).GetAwaiter().GetResult();
        }

        public async Task AddBlockAsync(List<Transaction> transactions, string author = "Colisiym", bool checkBalances = true)
        {
            Block block;
            lock (_stateLock)
            {
                block = CreateCandidate(transactions, author, checkBalances);
            }

            await _miningService.MineBlockAsync(block, block.DifficultyMining).ConfigureAwait(false);
            if (!TryAppendMinedBlock(block))
            {
                throw new InvalidOperationException("The chain changed while mining the block.");
            }
        }

        public void AddBlock(List<Transaction> transactions, string minerAddress, List<Transaction> mempool)
        {
            lock (_stateLock)
            {
                foreach (var tx in transactions)
                {
                    var validation = _transactionService.ValidateBalance(tx, Chain, mempool);
                    if (!validation.isValid)
                    {
                        throw new ArgumentException($"Invalid transaction: {validation.errorMessage}");
                    }
                }
            }

            AddBlockAsync(transactions, minerAddress, mempool).GetAwaiter().GetResult();
        }

        public Task AddBlockAsync(List<Transaction> transactions, string minerAddress, List<Transaction> mempool)
        {
            var blockTransactions = new List<Transaction>(transactions);
            blockTransactions.Insert(0,
                Transaction.CreateCoinbaseTransaction(minerAddress, _miningReward + transactions.Sum(tx => tx.Fee)));
            return AddBlockAsync(blockTransactions, "Colisiym");
        }

        private Block CreateCandidate(List<Transaction> transactions, string author, bool checkBalances)
        {
            if (!ValidateBlockTransactions(transactions, Chain, checkBalances))
            {
                throw new ArgumentException("Invalid transactions in the block.", nameof(transactions));
            }

            var transactionCopy = new List<Transaction>(transactions);
            var tip = Chain[^1];
            var now = DateTime.UtcNow;
            return new Block
            {
                Index = tip.Index + 1,
                Transactions = transactionCopy,
                PreviousHash = tip.Hash,
                TimeStamp = now < tip.TimeStamp ? tip.TimeStamp : now,
                Author = author,
                DifficultyMining = GetNextDifficulty(Chain),
                MerkleRoot = _merkleService.ComputeMerkleRoot(transactionCopy)
            };
        }

        private bool TryAppendMinedBlock(Block block)
        {
            lock (_stateLock)
            {
                if (block.PreviousHash != Chain[^1].Hash)
                {
                    return false;
                }

                AppendBlock(block);
            }

            StateChanged?.Invoke();
            return true;
        }

        public bool TryAddBlock(Block? block)
        {
            lock (_stateLock)
            {
                if (block == null || block.TimeStamp > DateTime.UtcNow.AddMinutes(2) ||
                    !ValidateBlock(block, Chain))
                {
                    return false;
                }

                AppendBlock(block);
            }

            StateChanged?.Invoke();
            return true;
        }

        private void AppendBlock(Block block)
        {
            Chain.Add(block);
            Difficulty = GetNextDifficulty(Chain);
            Mempool.RemoveTransactions(block.Transactions);
            RevalidateMempool();
        }

        private void RevalidateMempool()
        {
            var accepted = new List<Transaction>();
            var rejected = new List<Transaction>();
            foreach (var tx in Mempool.Pending)
            {
                if (_transactionService.ValidateBalance(tx, Chain, accepted).isValid)
                {
                    accepted.Add(tx);
                }
                else
                {
                    rejected.Add(tx);
                }
            }

            Mempool.RemoveTransactions(rejected);
        }

        public (bool isValid, string errorMessage) TryQueueTransaction(Transaction tx)
        {
            if (string.IsNullOrWhiteSpace(tx.Id))
            {
                return (false, "Transaction ID is required.");
            }

            (bool isValid, string errorMessage) result;
            lock (_stateLock)
            {
                if (tx.IsCoinbase || Chain.Any(block => block.Transactions.Any(confirmed => confirmed.Id == tx.Id)))
                {
                    return (false, "Transaction is a mining reward or has already been confirmed.");
                }

                var validation = _transactionService.ValidateTransaction(tx);
                if (!validation.isValid)
                {
                    return validation;
                }

                if (!_balanceService.HasSufficientBalance(tx.From, tx.Amount + tx.Fee, Chain, Mempool.Pending.ToList()))
                {
                    return (false, "Insufficient balance for the transaction.");
                }

                result = Mempool.AddTransaction(tx);
            }

            if (result.isValid)
            {
                StateChanged?.Invoke();
            }

            return result;
        }

        public decimal GetBalance(string address)
        {
            return _balanceService.GetBalance(address, GetChainSnapshot());
        }

        public decimal GetAvailableBalance(string address)
        {
            return GetWalletBalance(address).Available;
        }

        public (decimal Confirmed, decimal Reserved, decimal Available) GetWalletBalance(string address)
        {
            lock (_stateLock)
            {
                var confirmed = _balanceService.GetBalance(address, Chain);
                var reserved = Mempool.Pending.Where(tx => tx.From == address).Sum(tx => tx.Amount + tx.Fee);
                return (confirmed, reserved, confirmed - reserved);
            }
        }

        public List<Transaction> GetPendingTransactions()
        {
            lock (_stateLock)
            {
                return Mempool.Pending.ToList();
            }
        }

        public List<Block> GetChainSnapshot()
        {
            lock (_stateLock)
            {
                return Chain.ToList();
            }
        }

        public (List<Block> Chain, List<Transaction> Pending) GetStateSnapshot()
        {
            lock (_stateLock)
            {
                return (Chain.ToList(), Mempool.Pending.ToList());
            }
        }

        public bool TryRestoreState(
            List<Block>? savedChain,
            List<Transaction>? savedPending)
        {
            if (savedChain == null || savedPending == null)
                return false;

            lock (_stateLock)
            {
                if (!IsChainValid(savedChain))
                    return false;

                var confirmedIds = savedChain
                    .SelectMany(block => block.Transactions)
                    .Select(tx => tx.Id)
                    .ToHashSet();

                var restoredPool = new Mempool(_transactionService);
                var accepted = new List<Transaction>();

                foreach (var tx in savedPending)
                {
                    if (tx == null || tx.IsCoinbase ||
                        string.IsNullOrWhiteSpace(tx.Id) ||
                        confirmedIds.Contains(tx.Id))
                    {
                        continue;
                    }

                    if (!_transactionService.ValidateTransaction(tx).isValid ||
                        !_balanceService.HasSufficientBalance(
                            tx.From, tx.Amount + tx.Fee, savedChain, accepted))
                    {
                        continue;
                    }

                    if (restoredPool.AddTransaction(tx).isValid)
                        accepted.Add(tx);
                }

                Chain = savedChain.ToList();
                Mempool = restoredPool;
                Difficulty = GetNextDifficulty(Chain);
                return true;
            }
        }

        private int GetNextDifficulty(List<Block> chain)
        {
            int height = chain.Count - 1;
            if (height == 0)
            {
                return _initialDifficulty;
            }

            var tip = chain[^1];
            if (height % _adjustEveryNBlocks != 0)
            {
                return tip.DifficultyMining;
            }

            // Every node calculates the adjustment from the same block timestamps.
            var firstRecentBlock = chain[chain.Count - _adjustEveryNBlocks];
            var averageSeconds = (tip.TimeStamp - firstRecentBlock.TimeStamp).TotalSeconds / (_adjustEveryNBlocks - 1);
            if (averageSeconds < (double)_targetBlockTime)
            {
                return Math.Min(64, tip.DifficultyMining + 1);
            }

            return averageSeconds > (double)_targetBlockTime
                ? Math.Max(1, tip.DifficultyMining - 1)
                : tip.DifficultyMining;
        }

        public void PrintDifficultyHistory()
        {
            foreach (var block in GetChainSnapshot())
            {
                Console.WriteLine($"Block: {block.Index} | Difficulty: {block.DifficultyMining} | Attempts: {block.Nonce} | MiningDuration: {block.MiningDuration} seconds");
            }
        }

        public bool IsValid()
        {
            return IsChainValid(GetChainSnapshot());
        }

        public static BigInteger GetChainWork(IEnumerable<Block> chain)
        {
            var work = BigInteger.Zero;
            foreach (var block in chain)
            {
                work += BigInteger.Pow(16, block.DifficultyMining);
            }
            return work;
        }

        public bool TryReplaceChain(List<Block>? candidate)
        {
            if (candidate == null || !IsChainValid(candidate))
            {
                return false;
            }

            var candidateWork = GetChainWork(candidate);
            lock (_stateLock)
            {
                if (candidateWork <= GetChainWork(Chain))
                {
                    return false;
                }

                var confirmedIds = candidate.SelectMany(block => block.Transactions).Select(tx => tx.Id).ToHashSet();
                var pending = Mempool.Pending
                    .Concat(Chain.SelectMany(block => block.Transactions))
                    .Where(tx => !tx.IsCoinbase && !confirmedIds.Contains(tx.Id))
                    .DistinctBy(tx => tx.Id);
                var restored = new List<Transaction>();
                foreach (var tx in pending)
                {
                    if (_transactionService.ValidateTransaction(tx).isValid &&
                        _balanceService.HasSufficientBalance(tx.From, tx.Amount + tx.Fee, candidate, restored))
                    {
                        restored.Add(tx);
                    }
                }

                Chain = candidate.ToList();
                Difficulty = GetNextDifficulty(Chain);
                Mempool.RemoveTransactions(Mempool.Pending.ToList());
                foreach (var tx in restored)
                {
                    Mempool.AddTransaction(tx);
                }
            }

            StateChanged?.Invoke();
            return true;
        }

        public bool IsChainValid(List<Block>? chain)
        {
            if (chain == null || chain.Count == 0 || chain[0] is not { Index: 0 } genesis ||
                genesis.Hash != _genesisHash || genesis.Transactions?.Count != 0 || !ValidateBlockHash(genesis))
            {
                return false;
            }

            var maxTimestamp = DateTime.UtcNow.AddMinutes(2);
            var prefix = new List<Block> { genesis };
            foreach (var block in chain.Skip(1))
            {
                if (block == null || block.TimeStamp > maxTimestamp || !ValidateBlock(block, prefix))
                {
                    return false;
                }
                prefix.Add(block);
            }
            return true;
        }

        private bool ValidateBlock(Block block, List<Block> chain)
        {
            var tip = chain[^1];
            return block.Index == tip.Index + 1 &&
                block.PreviousHash == tip.Hash &&
                block.TimeStamp.Kind == DateTimeKind.Utc &&
                block.TimeStamp >= tip.TimeStamp &&
                block.DifficultyMining == GetNextDifficulty(chain) &&
                ValidateBlockHash(block) &&
                ValidateBlockTransactions(block.Transactions, chain);
        }

        private bool ValidateBlockHash(Block block)
        {
            return block.DifficultyMining is >= 1 and <= 64 &&
                block.Hash?.Length == 64 &&
                block.Hash.StartsWith(new string('0', block.DifficultyMining), StringComparison.Ordinal) &&
                block.Hash == _hashingService.ComputeBlockHash(block) &&
                block.Transactions != null &&
                block.Transactions.All(tx => tx != null) &&
                block.MerkleRoot == _merkleService.ComputeMerkleRoot(block.Transactions);
        }

        private bool ValidateBlockTransactions(List<Transaction> transactions, List<Block> chain, bool checkBalances = true)
        {
            if (transactions.Count == 0)
            {
                return false;
            }

            var ids = chain.SelectMany(block => block.Transactions).Select(tx => tx.Id).ToHashSet();
            var spent = new List<Transaction>();
            decimal fees = 0;
            foreach (var tx in transactions)
            {
                if (tx == null || string.IsNullOrWhiteSpace(tx.Id) || !ids.Add(tx.Id))
                {
                    return false;
                }

                if (tx.IsCoinbase)
                {
                    if (tx != transactions[0] || tx.From != "COINBASE" || tx.Fee != 0 ||
                        string.IsNullOrWhiteSpace(tx.To) || !WalletService.IsValidAddress(tx.To))
                    {
                        return false;
                    }
                    continue;
                }

                if (!_transactionService.ValidateTransaction(tx).isValid ||
                    (checkBalances && !_balanceService.HasSufficientBalance(tx.From, tx.Amount + tx.Fee, chain, spent)))
                {
                    return false;
                }
                if (tx.Fee > decimal.MaxValue - _miningReward - fees)
                {
                    return false;
                }
                fees += tx.Fee;
                spent.Add(tx);
            }

            return !transactions[0].IsCoinbase ||
                transactions[0].Amount == _miningReward + fees;
        }

        public void SearchBlockByIndex(int index)
        {
            var block = Chain.FirstOrDefault(b => b.Index == index);
            if (block != null)
            {
                Console.WriteLine($"Index: {block.Index}");
                Console.WriteLine($"Hash: {block.Hash}");
                Console.WriteLine($"Data: {block.Data}");
                Console.WriteLine($"Previous Hash: {block.PreviousHash}");
                Console.WriteLine($"Timestamp: {block.TimeStamp}");
                Console.WriteLine($"Author: {block.Author}");
            }
            else
            {
                Console.WriteLine($"Block with index {index} not found.");
            }
        }


        public void SearchEventByText(string text)
        {
            var blocks = Chain.FindAll(b => b.Data.Contains(text));
            if (blocks.Count > 0)
            {
                foreach (var block in blocks)
                {
                    Console.WriteLine($"Block Index: {block.Index}");
                    Console.WriteLine($"Block Hash: {block.Hash}");
                    Console.WriteLine($"Previous Hash: {block.PreviousHash}");
                    Console.WriteLine($"Data: {block.Data}");
                    Console.WriteLine($"Timestamp: {block.TimeStamp}");
                    Console.WriteLine($"Author: {block.Author}");
                    Console.WriteLine(new string('-', 30));
                }
            }
            else
            {
                Console.WriteLine($"No blocks found containing the text '{text}'.");
            }
        }

        public TransactionLookup FindTransaction(string id)
        {
            var (chain, pending) = GetStateSnapshot();
            foreach (var block in chain)
            {
                var tx = block.Transactions.FirstOrDefault(t => string.Equals(t.Id, id, StringComparison.OrdinalIgnoreCase));
                if (tx != null)
                {
                    return new TransactionLookup(tx, block, chain[^1].Index - block.Index + 1);
                }
            }

            var pendingTx = pending.FirstOrDefault(t => string.Equals(t.Id, id, StringComparison.OrdinalIgnoreCase));
            return new TransactionLookup(pendingTx, null, 0);
        }

        public void SearchTransactionById(string id)
        {
            var result = FindTransaction(id);
            if (result.Transaction == null)
            {
                Console.WriteLine($"Transaction with Id '{id}' not found.");
                return;
            }

            Console.WriteLine(result.Transaction);
            Console.WriteLine($"Status: {result.Status}");
            Console.WriteLine(result.Block != null ? $"Block: #{result.Block.Index}" : "Block: none");
            Console.WriteLine($"Confirmations: {result.Confirmations}");
        }

        public MerkleProofResponse GetTransactionProof(string id)
        {
            var result = FindTransaction(id);
            var proof = result.Transaction != null && result.Block != null
                ? _merkleService.CreateProof(result.Block, result.Block.Transactions.IndexOf(result.Transaction))
                : null;
            return new MerkleProofResponse(result.Status, proof);
        }

        public MerkleProofVerification VerifyTransactionProof(string requestedId, MerkleProof? proof)
        {
            if (proof?.Transaction == null || string.IsNullOrWhiteSpace(proof.BlockHash) ||
                !string.Equals(proof.Transaction.Id, requestedId, StringComparison.OrdinalIgnoreCase))
            {
                return MerkleProofVerification.InvalidProof;
            }

            var chain = GetChainSnapshot();
            var block = chain.FirstOrDefault(candidate => candidate.Hash == proof.BlockHash);
            if (block == null)
            {
                return MerkleProofVerification.BlockNotFound;
            }

            if (!IsChainValid(chain))
            {
                return MerkleProofVerification.InvalidLocalChain;
            }

            return proof.BlockIndex == block.Index &&
                _merkleService.VerifyProof(proof, block.MerkleRoot, block.Transactions.Count) &&
                _transactionService.ValidateTransaction(proof.Transaction).isValid
                ? MerkleProofVerification.Valid
                : MerkleProofVerification.InvalidProof;
        }

        // Поиск транзакций по пользователю (1 - все, 2 - только отправленные, 3 - только полученные)
        public void SearchTransactionsByUser(string user, string filter = "1")
        {
            bool found = false;

            foreach (var block in GetChainSnapshot())
            {
                foreach (var tx in block.Transactions)
                {
                    bool isSender = tx.From.Equals(user, StringComparison.OrdinalIgnoreCase);
                    bool isReceiver = tx.To.Equals(user, StringComparison.OrdinalIgnoreCase);

                    bool match = filter switch
                    {
                        "2" => isSender,
                        "3" => isReceiver,
                        _ => isSender || isReceiver
                    };

                    if (match)
                    {
                        Console.WriteLine($"[Block #{block.Index}] {tx}");
                        found = true;
                    }
                }
            }

            if (!found)
            {
                Console.WriteLine($"No transactions found for user '{user}'.");
            }
        }

        // Рівень 3. Blockchain Audit
        public void AuditBlockchain()
        {
            bool isChainValid = true;
            var seenTransactionIds = new List<string>();
            var userOps = new Dictionary<string, int>();

            var chain = GetChainSnapshot();
            int totalBlocks = chain.Count;
            int totalTransactions = 0;
            decimal totalAmount = 0;

            for (int i = 1; i < chain.Count; i++)
            {
                var currentBlock = chain[i];
                var previousBlock = chain[i - 1];

                if (currentBlock.Hash != _hashingService.ComputeBlockHash(currentBlock))
                {
                    Console.WriteLine($"Invalid block #{currentBlock.Index}: wrong Hash");
                    isChainValid = false;
                }

                if (currentBlock.PreviousHash != previousBlock.Hash)
                {
                    Console.WriteLine($"Invalid block #{currentBlock.Index}: wrong PreviousHash");
                    isChainValid = false;
                }

                foreach (var tx in currentBlock.Transactions)
                {
                    totalTransactions++;
                    totalAmount += tx.Amount;

                    if (tx.From != "COINBASE")
                    {
                        if (!userOps.ContainsKey(tx.From)) userOps[tx.From] = 0;
                        userOps[tx.From]++;
                    }
                    if (!userOps.ContainsKey(tx.To)) userOps[tx.To] = 0;
                    userOps[tx.To]++;

                    if (seenTransactionIds.Contains(tx.Id))
                    {
                        Console.WriteLine($"Invalid block #{currentBlock.Index}: duplicate Transaction Id {tx.Id}");
                        isChainValid = false;
                    }
                    else
                    {
                        seenTransactionIds.Add(tx.Id);
                    }

                    if (!tx.IsCoinbase)
                    {
                        var check = _transactionService.ValidateTransaction(tx);
                        if (!check.isValid)
                        {
                            Console.WriteLine($"Invalid block #{currentBlock.Index}: transaction error ({check.errorMessage})");
                            isChainValid = false;
                        }
                    }
                }
            }

            string topUser = "None";
            if (userOps.Count > 0)
            {
                var max = userOps.OrderByDescending(x => x.Value).First();
                topUser = $"{max.Key} ({max.Value} tx)";
            }

            Console.WriteLine("------------------------------");
            Console.WriteLine($"Blocks count: {totalBlocks}");
            Console.WriteLine($"Transactions count: {totalTransactions}");
            Console.WriteLine($"Total amount: {totalAmount}");
            Console.WriteLine($"Most active user: {topUser}");
            Console.WriteLine($"Blockchain valid: {isChainValid}");
            Console.WriteLine("------------------------------");
        }

        // Economy Audit — финансовый анализ состояния блокчейна
        public void EconomyAudit(List<Wallet> wallets)
        {
            var chain = GetChainSnapshot();
            decimal totalWalletBalances = 0;
            decimal totalFeesPaid = 0;
            decimal totalCoinbaseAmount = 0;

            foreach (var block in chain)
            {
                foreach (var tx in block.Transactions)
                {
                    if (tx.IsCoinbase)
                    {
                        totalCoinbaseAmount += tx.Amount;
                    }
                    else
                    {
                        totalFeesPaid += tx.Fee;
                    }
                }
            }

            // Монеты, созданные майнингом без учета комиссий
            decimal totalMinedCoinsWithoutFees = totalCoinbaseAmount - totalFeesPaid;

            Console.WriteLine("------------------------------");
            Console.WriteLine("Economy Audit:");
            Console.WriteLine("Wallet Balances:");
            foreach (var wallet in wallets)
            {
                var balance = _balanceService.GetBalance(wallet.Address, chain);
                totalWalletBalances += balance;
                Console.WriteLine($"  {wallet.Name} ({wallet.Address}): {balance}");
            }
            Console.WriteLine($"Total sum of all wallet balances: {totalWalletBalances}");
            Console.WriteLine($"Total fees paid: {totalFeesPaid}");
            Console.WriteLine($"Total coins created by mining (without fees): {totalMinedCoinsWithoutFees}");
            Console.WriteLine($"Economy valid (balances == mined coins): {totalWalletBalances == totalMinedCoinsWithoutFees}");
            Console.WriteLine("------------------------------");
        }

    }
}
