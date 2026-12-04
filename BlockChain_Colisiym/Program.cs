using BlockChain_Colisiym.Models;
using BlockChain_Colisiym.Services;

var displayService = new DisplayService();
var blockChainService = new BlockChain();
var transactionService = new TransactionService();
var balanceService = new BalanceService();
var walletService = new WalletService();

var alicewallet = walletService.CreateWallet("Alice");
var bobwallet = walletService.CreateWallet("Bob");
var charliewallet = walletService.CreateWallet("Charlie");

decimal GetAvailableBalance(string address)
{
    var balance = balanceService.GetBalance(address, blockChainService.Chain);
    foreach (var tx in blockChainService.Mempool.Pending)
    {
        if (tx.From == address) balance -= tx.Amount;
    }
    return balance;
}

Wallet SelectWallet(string prompt)
{
    Console.WriteLine(prompt);
    Console.WriteLine($"1. Alice ({alicewallet.Address}) - Balance: {GetAvailableBalance(alicewallet.Address)}");
    Console.WriteLine($"2. Bob ({bobwallet.Address}) - Balance: {GetAvailableBalance(bobwallet.Address)}");
    Console.WriteLine($"3. Charlie ({charliewallet.Address}) - Balance: {GetAvailableBalance(charliewallet.Address)}");
    Console.Write("Select: ");
    var choice = Console.ReadLine();
    return choice switch
    {
        "2" => bobwallet,
        "3" => charliewallet,
        _ => alicewallet
    };
}

while (true)
{
    Console.WriteLine();
    Console.WriteLine($"Blocks: {blockChainService.Chain.Count - 1} | Current Reward: {blockChainService.GetCurrentReward()} coins");
    Console.WriteLine("1. Mine Block");
    Console.WriteLine("2. Mine N Blocks (Halving Test)");
    Console.WriteLine("3. Add Transaction");
    Console.WriteLine("4. Display Balances");
    Console.WriteLine("5. Display Chain");
    Console.WriteLine("6. Validate Chain");
    Console.WriteLine("0. Exit");
    Console.Write("Choice: ");

    var enter = Console.ReadLine();
    Console.WriteLine();

    switch (enter)
    {
        case "1":
            var reward = blockChainService.GetCurrentReward();
            var miner = SelectWallet($"Who will mine the block (+{reward} coins)?");
            try
            {
                await blockChainService.MineBlockAsync(miner.Address);
                Console.WriteLine($"Block #{blockChainService.Chain.Count - 1} mined! {miner.Name} received {reward} coins.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            break;

        case "2":
            var halvingMiner = SelectWallet("Who will mine the blocks?");
            Console.Write("How many blocks to mine: ");
            if (int.TryParse(Console.ReadLine(), out int count) && count > 0)
            {
                for (int i = 0; i < count; i++)
                {
                    var currentReward = blockChainService.GetCurrentReward();
                    await blockChainService.MineBlockAsync(halvingMiner.Address);
                    int blockIndex = blockChainService.Chain.Count - 1;
                    decimal minerBalance = balanceService.GetBalance(halvingMiner.Address, blockChainService.Chain);
                    Console.WriteLine($"Block #{blockIndex} | Reward: {currentReward} | {halvingMiner.Name} balance: {minerBalance}");
                }
                Console.WriteLine($"Next block reward: {blockChainService.GetCurrentReward()}");
            }
            else
            {
                Console.WriteLine("Invalid block count.");
            }
            break;

        case "3":
            var sender = SelectWallet("From:");
            var receiver = SelectWallet("To:");
            Console.Write("Amount: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                try
                {
                    var tx = transactionService.CreateTransaction(sender.Address, receiver.Address, amount, sender);
                    var balanceCheck = transactionService.ValidateBalance(tx, blockChainService.Chain, blockChainService.Mempool.Pending.ToList());
                    if (!balanceCheck.isValid)
                    {
                        Console.WriteLine($"Error: {balanceCheck.errorMessage}");
                    }
                    else
                    {
                        var addResult = blockChainService.Mempool.AddTransaction(tx);
                        if (!addResult.isValid)
                            Console.WriteLine($"Error: {addResult.errorMessage}");
                        else
                            Console.WriteLine($"Transaction added: {sender.Name} -> {receiver.Name} ({amount} coins)");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
            break;

        case "4":
            Console.WriteLine($"Current mining reward: {blockChainService.GetCurrentReward()} coins");
            Console.WriteLine($"Alice ({alicewallet.Address}): {balanceService.GetBalance(alicewallet.Address, blockChainService.Chain)}");
            Console.WriteLine($"Bob ({bobwallet.Address}): {balanceService.GetBalance(bobwallet.Address, blockChainService.Chain)}");
            Console.WriteLine($"Charlie ({charliewallet.Address}): {balanceService.GetBalance(charliewallet.Address, blockChainService.Chain)}");
            break;

        case "5":
            displayService.DisplayChain(blockChainService);
            break;

        case "6":
            Console.WriteLine($"Is chain valid? {blockChainService.IsValid()}");
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Invalid option.");
            break;
    }
}
