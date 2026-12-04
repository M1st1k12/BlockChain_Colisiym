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
    Console.WriteLine("1. Mine Block");
    Console.WriteLine("2. Add Transaction");
    Console.WriteLine("3. Test Tamper Amount");
    Console.WriteLine("4. Test Fake Signature (Bob signs for Alice)");
    Console.WriteLine("5. Display Chain");
    Console.WriteLine("6. Validate Chain");
    Console.WriteLine("0. Exit");
    Console.Write("Choice: ");

    var enter = Console.ReadLine();
    Console.WriteLine();

    switch (enter)
    {
        case "1":
            var miner = SelectWallet("Who will mine the block (+50 coins)?");
            try
            {
                await blockChainService.MineBlockAsync(miner.Address);
                Console.WriteLine($"Block mined! {miner.Name} received 50 coins.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            break;

        case "2":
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

        case "3":
            var tamperedTx = transactionService.CreateTransaction(alicewallet.Address, bobwallet.Address, 10, alicewallet);
            tamperedTx.Amount = 1000;
            Console.WriteLine("Alice signed tx for 10 coins, then amount was changed to 1000.");

            var tamperCheck = blockChainService.Mempool.AddTransaction(tamperedTx);
            Console.WriteLine(tamperCheck.isValid ? "Mempool: accepted" : $"Mempool rejected: {tamperCheck.errorMessage}");

            try
            {
                await blockChainService.AddBlockAsync(new List<Transaction> { tamperedTx });
                Console.WriteLine("Blockchain: accepted");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Blockchain rejected: {ex.Message}");
            }
            break;

        case "4":
            // From = Alice, подпись чужим кошельком Bob (ключ Alice)
            var fakeTx1 = new Transaction(alicewallet.Address, bobwallet.Address, 15, alicewallet.PublicKey);
            fakeTx1.Signature = bobwallet.Sign(fakeTx1.GetDataToSign());
            Console.WriteLine("Test 1: From = Alice, signed with bob.Sign() (Alice PublicKey)");

            var check1 = blockChainService.Mempool.AddTransaction(fakeTx1);
            Console.WriteLine(check1.isValid ? "Mempool: accepted" : $"Mempool rejected: {check1.errorMessage}");

            try
            {
                await blockChainService.AddBlockAsync(new List<Transaction> { fakeTx1 });
                Console.WriteLine("Blockchain: accepted");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Blockchain rejected: {ex.Message}");
            }

            // From = Alice, подпись и ключ чужого кошелька Bob
            var fakeTx2 = new Transaction(alicewallet.Address, bobwallet.Address, 15, bobwallet.PublicKey);
            fakeTx2.Signature = bobwallet.Sign(fakeTx2.GetDataToSign());
            Console.WriteLine("Test 2: From = Alice, signed with bob.Sign() (Bob PublicKey)");

            var check2 = blockChainService.Mempool.AddTransaction(fakeTx2);
            Console.WriteLine(check2.isValid ? "Mempool: accepted" : $"Mempool rejected: {check2.errorMessage}");

            try
            {
                await blockChainService.AddBlockAsync(new List<Transaction> { fakeTx2 });
                Console.WriteLine("Blockchain: accepted");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Blockchain rejected: {ex.Message}");
            }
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
