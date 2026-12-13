using System.Net;
using System.Net.Sockets;
using BlockChain_Colisiym.Models;
using BlockChain_Colisiym.Services;

//var blockChainService = new BlockChain();
//var displayService = new DisplayService();

//blockChainService.AddBlock("alex send bob 100");
//blockChainService.AddBlock("bob send alex 50");
//blockChainService.AddBlock("Eva send frank 25");
//blockChainService.AddBlock("Dave send eva 10");

//displayService.DisplayChain(blockChainService);
//var isValid = blockChainService.IsValid();
//if (isValid)
//{
//    Console.WriteLine("The blockchain is valid.");
//}
//else
//{
//    Console.WriteLine("The blockchain is not valid.");
//}


//blockChainService.Chain[2].Data = "bob send alex 500"; // Изменяем данные блока с индексом 2

//displayService.DisplayChain(blockChainService);

//isValid = blockChainService.IsValid();
//if (isValid)
//{
//    Console.WriteLine("The blockchain is valid.");
//}
//else
//{
//    Console.WriteLine("The blockchain is not valid.");
//}

//var blockChainService = new BlockChain(5);
//var blockChainService = new BlockChain("Sasha");
//DisplayService displayService = new DisplayService();
//
//blockChainService.AddBlock("alex send 1 BTC Bob ");
//
//displayService.DisplayChain(blockChainService);
//Console.WriteLine($"Is blockchain valid? {blockChainService.IsValid()}");

//using System.Diagnostics;
//
////var blockChainService = new BlockChain("Sash");
//var blockChainService = new BlockChain(5);
//DisplayService displayService = new DisplayService();
//
//Stopwatch sw1 = Stopwatch.StartNew();
//await blockChainService.AddBlockAsync("alex send 1 BTC Bob ");
//await blockChainService.AddBlockAsync("Bob 0.5 BTC to Charlie");
//await blockChainService.AddBlockAsync("Charlie 0.2 BTC to Dave");
//sw1.Stop();
//
//displayService.DisplayChain(blockChainService);
//Console.WriteLine($"Is blockchain valid? {blockChainService.IsValid()}");
//Console.WriteLine($"time: {sw1.ElapsedMilliseconds} ms");

//var displayService = new DisplayService();
//var blockChainService = new BlockChain();
//
//while (true)
//{
//    Console.ReadLine();
//    Console.Clear();
//    Console.WriteLine("Select an option:");
//    Console.WriteLine("1. Add Block");
//    Console.WriteLine("2. Display Chain");
    //    Console.WriteLine("3. Validate Chain");
//    Console.WriteLine("4. Add 8 Blocks");
//    Console.WriteLine("5. Difficulty History");
//    Console.WriteLine("0. Exit");
//    var enter = Console.ReadLine();
//    switch (enter)
//    {
//        case "1":
//            await blockChainService.AddBlockAsync("Bob send 100 coins to Alice");
//            break;
//        case "2":
//            displayService.DisplayChain(blockChainService);
//            break;
//        case "3":
//            var isValid = blockChainService.IsValid();
//            Console.WriteLine($"Is blockchain valid? {isValid}");
//            break;
//        case "4":
//            for (int i = 0; i < 8; i++)
//            {
//                await blockChainService.AddBlockAsync($"Block {i + 1} data");
//            }
//            break;
//        case "5":
//            blockChainService.PrintDifficultyHistory();
//            break;
//        case "0":
//            return; // Exit the application
//        default:
//            Console.WriteLine("Invalid option.");
//            break;
//    }
//}

//var displayService = new DisplayService();
//var blockChainService = new BlockChain();
//var tempListTransaction = new List<Transaction>();
//var transactionService = new TransactionService();
//
//// Стартовые 4 блока и 12 разных транзакций
//await blockChainService.AddBlockAsync(new List<Transaction>
//{
//    transactionService.CreateTransaction("Alex", "Bob", 50),
//    transactionService.CreateTransaction("Bob", "Eva", 20),
//    transactionService.CreateTransaction("Eva", "Dave", 15)
//});
//
//await blockChainService.AddBlockAsync(new List<Transaction>
//{
//    transactionService.CreateTransaction("Dave", "Alex", 10),
//    transactionService.CreateTransaction("Alex", "Eva", 35),
//    transactionService.CreateTransaction("Bob", "Dave", 40)
//});
//
//await blockChainService.AddBlockAsync(new List<Transaction>
//{
//    transactionService.CreateTransaction("Eva", "Alex", 25),
//    transactionService.CreateTransaction("Dave", "Bob", 60),
//    transactionService.CreateTransaction("Alex", "Dave", 12)
//});
//
//await blockChainService.AddBlockAsync(new List<Transaction>
//{
//    transactionService.CreateTransaction("Bob", "Alex", 30),
//    transactionService.CreateTransaction("Eva", "Bob", 18),
//    transactionService.CreateTransaction("Dave", "Eva", 45)
//});
//
//while (true)
//{
//    Console.WriteLine();
//    Console.WriteLine("Select an option:");
//    Console.WriteLine("1. Add Block");
//    Console.WriteLine("2. Add Transaction");
//    Console.WriteLine("3. Display Chain");
//    Console.WriteLine("4. Display Transaction");
//    Console.WriteLine("5. Chain Valid");
//    Console.WriteLine("6. Add 20 Blocks");
//    Console.WriteLine("7. Search Transaction by Id");
//    Console.WriteLine("8. Search Transactions by User");
//    Console.WriteLine("0. Exit");
//    Console.Write("Choice: ");
//    var enter = Console.ReadLine();
//    Console.WriteLine();
//
//    switch (enter)
//    {
//        case "1":
//            await blockChainService.AddBlockAsync(tempListTransaction);
//            tempListTransaction.Clear();
//            Console.WriteLine("Block added.");
//            break;
//        case "2":
//            Console.Write("From: ");
//            var from = Console.ReadLine();
//            Console.Write("To: ");
//            var to = Console.ReadLine();
//            Console.Write("Amount: ");
//            var amount = decimal.Parse(Console.ReadLine());
//            tempListTransaction.Add(transactionService.CreateTransaction(from, to, amount));
//            Console.WriteLine("Transaction added.");
//            break;
//        case "3":
//            displayService.DisplayChain(blockChainService);
//            break;
//        case "4":
//            displayService.DisplayTransactions(tempListTransaction);
//            break;
//        case "5":
//            var isValid = blockChainService.IsValid();
//            Console.WriteLine($"Is chain valid? {isValid}");
//            break;
//        case "6":
//            for (int i = 0; i < 20; i++)
//            {
//                await blockChainService.AddBlockAsync(tempListTransaction);
//                tempListTransaction.Clear();
//            }
//            Console.WriteLine("20 blocks added.");
//            break;
//        case "7":
//            Console.Write("Enter Transaction Id: ");
//            var txId = Console.ReadLine();
//            blockChainService.SearchTransactionById(txId);
//            break;
//        case "8":
//            Console.Write("Enter user name: ");
//            var user = Console.ReadLine();
//            Console.WriteLine("Filter: 1 - All, 2 - Sent only, 3 - Received only");
//            Console.Write("Select filter: ");
//            var filter = Console.ReadLine();
//            blockChainService.SearchTransactionsByUser(user, filter);
//            break;
//        case "0":
//            return;
//        default:
//            Console.WriteLine("Invalid option. Please try again.");
//            break;
//    }
//}

var displayService = new DisplayService();
var blockChainService = new BlockChain();
//var tempListTransaction = new List<Transaction>();
var transactionService = new TransactionService();

int localPort = 0;
var knownPeers = new List<PeerState>();
if (args.Length != 0 && !TryReadNetworkArguments())
{
    Console.Error.WriteLine("Usage: BlockChain_Colisiym [local-port [peer-ip:port or peer-port ...]].");
    Environment.ExitCode = 1;
    return;
}

bool TryReadNetworkArguments()
{
    if (!int.TryParse(args[0], out localPort) || localPort is < 1 or > 65535)
    {
        return false;
    }

    foreach (var argument in args.Skip(1))
    {
        if (int.TryParse(argument, out int port))
        {
            if (port is < 1 or > 65535 || port == localPort)
            {
                return false;
            }
            knownPeers.Add(new PeerState("127.0.0.1", port));
        }
        else if (IPEndPoint.TryParse(argument, out var endpoint) && endpoint.Port > 0)
        {
            knownPeers.Add(new PeerState(endpoint.Address.ToString(), endpoint.Port));
        }
        else
        {
            return false;
        }
    }

    return true;
}
var walletService = new WalletService();
NodeStateStore stateStore;
List<Wallet> wallets;
Wallet activeWallet;

try
{
    var dataDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "BlockChain_Colisiym",
        localPort == 0 ? "standalone" : $"node-{localPort}");

    stateStore = new NodeStateStore(dataDirectory);
    var saved = stateStore.Load();

    if (saved == null)
    {
        wallets = new List<Wallet>
        {
            walletService.CreateWallet("Bob"),
            walletService.CreateWallet("Alice"),
            walletService.CreateWallet("Charlie")
        };
        activeWallet = wallets[1];
    }
    else
    {
        if (saved.Wallets == null || saved.Peers == null)
            throw new InvalidDataException("Wallet or peer data is missing.");

        wallets = saved.Wallets.Select(walletService.RestoreWallet).ToList();

        activeWallet = wallets.FirstOrDefault(wallet => wallet.Address == saved.ActiveWalletAddress)
            ?? throw new InvalidDataException("The saved active wallet was not found.");

        if (saved.Peers.Any(peer => peer == null ||
                string.IsNullOrWhiteSpace(peer.Host) ||
                peer.Port is < 1 or > 65535))
        {
            throw new InvalidDataException("Saved peer data is invalid.");
        }

        if (!blockChainService.TryRestoreState(saved.Chain, saved.Pending))
            throw new InvalidDataException("Saved blockchain state is invalid.");

        knownPeers.AddRange(saved.Peers);
    }
}
catch (Exception exception) when (
    exception is IOException or InvalidDataException or UnauthorizedAccessException or
        System.Text.Json.JsonException or
        System.Security.Cryptography.CryptographicException)
{
    Console.Error.WriteLine($"Could not load node state: {exception.Message}");
    Environment.ExitCode = 1;
    return;
}

var saveLock = new object();
await using var p2p = localPort == 0 ? null : new P2pService(blockChainService, localPort);

void SaveNodeState()
{
    lock (saveLock)
    {
        try
        {
            var (chain, pending) = blockChainService.GetStateSnapshot();

            stateStore.Save(new NodeState(
                chain,
                pending,
                wallets.Select(wallet => wallet.ExportState()).ToList(),
                activeWallet.Address,
                p2p?.GetPeers().ToList() ?? knownPeers.Distinct().ToList()));
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"Could not save node state: {exception.Message}");
        }
    }
}

blockChainService.StateChanged += SaveNodeState;
if (p2p != null)
{
    try
    {
        foreach (var peer in knownPeers)
        {
            p2p.AddPeer(peer.Host, peer.Port);
        }
        p2p.PeersChanged += SaveNodeState;
        p2p.StartListening();
        Console.WriteLine($"P2P listening on port {localPort}.");
    }
    catch (SocketException exception)
    {
        Console.Error.WriteLine($"Could not start P2P listener: {exception.Message}");
        Environment.ExitCode = 1;
        return;
    }
}
SaveNodeState();
if (p2p != null && p2p.GetPeers().Length > 0)
{
    await p2p.JoinNetworkAsync();
    Console.WriteLine($"Network discovery finished. Known peers: {p2p.GetPeers().Length}.");
}

void DisplayWallets()
{
    for (int i = 0; i < wallets.Count; i++)
    {
        var wallet = wallets[i];
        var (confirmed, reserved, available) = blockChainService.GetWalletBalance(wallet.Address);
        var marker = wallet == activeWallet ? " [active]" : "";
        Console.WriteLine($"{i + 1}. {wallet.Name} ({wallet.Address}){marker}");
        Console.WriteLine($"   Confirmed: {confirmed} | Reserved: {reserved} | Available: {available}");
    }
}

void DisplayMerkleProof(string transactionId, MerkleProofResponse response)
{
    switch (response.Status)
    {
        case TransactionStatus.NotFound:
            Console.WriteLine("Transaction not found.");
            return;
        case TransactionStatus.Pending:
            Console.WriteLine("Transaction is in the mempool. A proof is available after confirmation.");
            return;
    }

    var verification = blockChainService.VerifyTransactionProof(transactionId, response.Proof);
    if (verification != MerkleProofVerification.Valid || response.Proof is not { } proof)
    {
        Console.WriteLine(verification switch
        {
            MerkleProofVerification.BlockNotFound => "Proof block is missing from the local chain. Sync the chain and retry.",
            MerkleProofVerification.InvalidLocalChain => "The local chain is invalid. The proof could not be verified.",
            _ => "Invalid Merkle proof."
        });
        return;
    }

    Console.WriteLine($"Merkle proof verified against local block #{proof.BlockIndex} ({proof.BlockHash}).");
    Console.WriteLine($"Transaction: {proof.Transaction.Id}");
    if (proof.Steps.Count == 0)
    {
        Console.WriteLine("No sibling hashes. The transaction is the sole leaf.");
    }
    foreach (var step in proof.Steps)
    {
        var side = step.IsLeft ? "Left" : "Right";
        Console.WriteLine($"{side} sibling: {step.Hash}");
    }
}

while (true)
{
    Console.WriteLine();
    Console.WriteLine($"Active wallet: {activeWallet.Name} ({activeWallet.Address})");
    Console.WriteLine("Select an option:");
    Console.WriteLine("1. Mine Block");
    Console.WriteLine("2. Add Transaction");
    Console.WriteLine("3. Display Chain");
    Console.WriteLine("4. Display Transactions");
    Console.WriteLine("5. Validate Chain");
    Console.WriteLine("6. List Wallets and Balances");
    Console.WriteLine("7. Address & Key Validation Demo");
    Console.WriteLine("8. Economy Audit");
    Console.WriteLine("9. Check Peers");
    Console.WriteLine("10. Sync Chain and Mempool");
    Console.WriteLine("11. Create Wallet");
    Console.WriteLine("12. Select Active Wallet");
    Console.WriteLine("13. Join Network");
    Console.WriteLine("14. Find Transaction");
    Console.WriteLine("15. Show Local Merkle Proof");
    Console.WriteLine("16. Request and Verify Merkle Proof");
    Console.WriteLine("0. Exit");

    var enter = Console.ReadLine();
    Console.WriteLine();
    switch (enter)
    {
        case "1":
            var miner = activeWallet;
            try
            {
                var block = await blockChainService.MineNextBlockAsync(miner.Address);
                if (block == null)
                {
                    Console.WriteLine("Mining stopped because a peer block advanced the chain. Try again.");
                    break;
                }

                Console.WriteLine($"Block mined! {miner.Name} received {block.Transactions[0].Amount} coins.");
                if (p2p != null)
                {
                    var sent = await p2p.SendBroadcastAsync(NetworkMessage.BlockType, block);
                    Console.WriteLine($"Sent block #{block.Index} to {sent} peer(s).");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            break;
        case "2":
            var sender = activeWallet;
            Console.Write("Recipient address: ");
            var recipient = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (recipient == null || !WalletService.IsValidAddress(recipient))
            {
                Console.WriteLine("Invalid recipient address.");
                break;
            }

            Console.Write("Enter Amount: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
            {
                Console.WriteLine("Enter an amount greater than zero.");
                break;
            }

            Console.Write("Enter Fee: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal fee) || fee < 0)
            {
                Console.WriteLine("Enter a nonnegative fee.");
                break;
            }

            try
            {
                var tx = transactionService.CreateTransaction(sender.Address, recipient, amount, fee, sender);
                var addResult = blockChainService.TryQueueTransaction(tx);
                if (!addResult.isValid)
                {
                    Console.WriteLine($"Error: {addResult.errorMessage}");
                    break;
                }

                Console.WriteLine($"Transaction added to Mempool: {sender.Name} -> {recipient} (Amount: {amount}, Fee: {fee})");
                if (p2p != null)
                {
                    await p2p.SendBroadcastAsync(NetworkMessage.TransactionType, tx);
                }
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine($"Error: {exception.Message}");
            }
            break;
        case "3":
            displayService.DisplayChain(blockChainService);
            break;
        case "4":
            displayService.DisplayMempool(blockChainService.GetPendingTransactions());
            break;
        case "5":
            var isValid = blockChainService.IsValid();
            Console.WriteLine($"Is chain valid? {isValid}");
            break;
        case "6":
            DisplayWallets();
            break;
        case "7":
            var demoSender = activeWallet;
            var demoRecipient = wallets.FirstOrDefault(wallet => wallet.Address != demoSender.Address);
            if (demoRecipient == null)
            {
                Console.WriteLine("Create a second wallet to run the signature demo.");
                break;
            }

            var validTransaction = transactionService.CreateTransaction(
                demoSender.Address,
                demoRecipient.Address,
                50,
                0,
                demoSender);
            var validTransactionResult =
                transactionService.ValidateTransaction(validTransaction);

            Console.WriteLine($"Valid transaction: {demoSender.Name} -> {demoRecipient.Name}, signed by {demoSender.Name}.");
            Console.WriteLine($"Accepted? {validTransactionResult.isValid}");

            var forgedTransaction = new Transaction(
                demoSender.Address,
                demoRecipient.Address,
                50,
                demoRecipient.PublicKey,
                0);

            forgedTransaction.Signature =
                demoRecipient.Sign(forgedTransaction.GetDataToSign());

            Console.WriteLine($"Invalid transaction: {demoSender.Name} -> {demoRecipient.Name}, signed by {demoRecipient.Name}.");
            var forgedValidation =
                transactionService.ValidateTransaction(forgedTransaction);

            Console.WriteLine($"Accepted? {forgedValidation.isValid}");
            Console.WriteLine($"Reason: {forgedValidation.errorMessage}");

            try
            {
                await blockChainService.AddBlockAsync(
                    new List<Transaction> { forgedTransaction },
                    demoSender.Address);
                Console.WriteLine("The forged transaction was added. This should not happen.");
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine($"Blockchain rejected forged transaction: {exception.Message}");
            }

            blockChainService.AuditBlockchain();
            break;
        case "8":
            blockChainService.EconomyAudit(wallets);
            break;
        case "9":
            if (p2p == null)
            {
                Console.WriteLine("No peers configured. Start with a local port and one or more peer ports.");
                break;
            }

            foreach (var (host, port, roundTripMs) in await p2p.CheckPeersAsync())
            {
                var status = roundTripMs.HasValue ? $"ONLINE ({roundTripMs.Value:F1} ms)" : "OFFLINE";
                Console.WriteLine($"{host}:{port} {status}");
            }
            break;
        case "10":
            if (p2p == null)
            {
                Console.WriteLine("No peers configured. Start with a local port and one or more peer ports.");
                break;
            }

            var updated = await p2p.SyncChainAsync();
            await p2p.SyncMempoolAsync();
            Console.WriteLine(updated ? "Chain synchronized." : "No valid chain with more proof of work received.");
            break;
        case "11":
            Console.Write("Wallet name: ");
            var name = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Wallet name is required.");
                break;
            }

            var newWallet = walletService.CreateWallet(name);
            lock (saveLock)
            {
                wallets.Add(newWallet);
            }

            SaveNodeState();
            Console.WriteLine($"Created wallet {newWallet.Name} ({newWallet.Address}).");
            break;
        case "12":
            DisplayWallets();
            Console.Write("Wallet number: ");
            if (!int.TryParse(Console.ReadLine(), out int walletNumber) ||
                walletNumber < 1 || walletNumber > wallets.Count)
            {
                Console.WriteLine("Invalid wallet number.");
                break;
            }

            lock (saveLock)
            {
                activeWallet = wallets[walletNumber - 1];
            }

            SaveNodeState();
            Console.WriteLine($"Selected wallet {activeWallet.Name} ({activeWallet.Address}).");
            break;
        case "13":
            if (p2p == null)
            {
                Console.WriteLine("Start with a local port to join the network.");
                break;
            }

            Console.Write("Seed peer IP:port (Enter to refresh known peers): ");
            var seed = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(seed))
            {
                if (!IPEndPoint.TryParse(seed.Trim(), out var endpoint) || endpoint.Port == 0)
                {
                    Console.WriteLine("Invalid peer endpoint.");
                    break;
                }

                if (!p2p.AddPeer(endpoint.Address.ToString(), endpoint.Port))
                {
                    Console.WriteLine("Peer is already known or is a local or unspecified endpoint.");
                    break;
                }
            }

            await p2p.JoinNetworkAsync();
            Console.WriteLine($"Network discovery finished. Known peers: {p2p.GetPeers().Length}.");
            break;
        case "14":
        case "15":
        case "16":
            Console.Write("Transaction ID: ");
            var transactionId = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(transactionId))
            {
                Console.WriteLine("Transaction ID is required.");
                break;
            }

            if (enter == "14")
            {
                blockChainService.SearchTransactionById(transactionId);
                break;
            }

            if (enter == "15")
            {
                DisplayMerkleProof(transactionId, blockChainService.GetTransactionProof(transactionId));
                break;
            }

            var proofPeers = p2p?.GetPeers();
            if (p2p == null || proofPeers == null || proofPeers.Length == 0)
            {
                Console.WriteLine("Join the network before requesting a proof from a peer.");
                break;
            }

            for (int i = 0; i < proofPeers.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {proofPeers[i].Host}:{proofPeers[i].Port}");
            }
            Console.Write("Peer number: ");
            if (!int.TryParse(Console.ReadLine(), out int proofPeerNumber) ||
                proofPeerNumber < 1 || proofPeerNumber > proofPeers.Length)
            {
                Console.WriteLine("Invalid peer number.");
                break;
            }

            var response = await p2p.RequestMerkleProofAsync(transactionId, proofPeers[proofPeerNumber - 1]);
            if (response == null)
            {
                Console.WriteLine("No Merkle proof response received.");
                break;
            }

            DisplayMerkleProof(transactionId, response);
            break;
        //case "6_old":
        //    for (int i = 0; i < 20; i++)
        //    {
        //        await blockChainService.MineBlockAsync(alicewallet.Address);
        //    }
        //    break;
        //case "8":
        //    var selectedWallet = SelectWallet("Select wallet to view transaction history:");
        //    displayService.PrintTransactionHistory(blockChainService, selectedWallet);
        //    break;
        //case "9":
        //    Console.Write("Enter Transaction Id: ");
        //    var txId = Console.ReadLine();
        //    blockChainService.SearchTransactionById(txId);
        //    break;
        //case "10":
        //    var searchWallet = SelectWallet("Select user wallet to search:");
        //    Console.WriteLine("Filter: 1 - All, 2 - Sent only, 3 - Received only");
        //    Console.Write("Select filter: ");
        //    var filter = Console.ReadLine();
        //    blockChainService.SearchTransactionsByUser(searchWallet.Address, filter);
        //    break;
        //case "11":
        //    blockChainService.AuditBlockchain();
        //    break;
        //case "12":
        //    if (blockChainService.Chain.Count > 1 && blockChainService.Chain[1].Transactions.Count > 0)
        //    {
        //        blockChainService.Chain[1].Transactions[0].Amount = 999;
        //        Console.WriteLine("Changed Block 1 transaction Amount to 999");
        //    }
        //    break;
        //case "13":
        //case "32":
        //    ...
        case "0":
        case null:
            return;
        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
}



