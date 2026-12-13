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
var peerPorts = new HashSet<int>();
if (args.Length != 0 && !TryReadPorts())
{
    Console.Error.WriteLine("Usage: BlockChain_Colisiym [local-port peer-port [peer-port ...]].");
    Environment.ExitCode = 1;
    return;
}

bool TryReadPorts()
{
    if (args.Length < 2 || !int.TryParse(args[0], out localPort) || localPort is < 1 or > 65535)
    {
        return false;
    }

    foreach (var argument in args.Skip(1))
    {
        if (!int.TryParse(argument, out int port) || port is < 1 or > 65535 || port == localPort)
        {
            return false;
        }
        peerPorts.Add(port);
    }

    return true;
}

await using var p2p = localPort == 0 ? null : new P2pService(blockChainService, localPort);
if (p2p != null)
{
    try
    {
        foreach (var port in peerPorts)
        {
            p2p.AddPeer("127.0.0.1", port);
        }
        p2p.StartListening();
        Console.WriteLine($"P2P listening on 127.0.0.1:{localPort}; peer ports: {string.Join(", ", peerPorts)}.");
    }
    catch (SocketException exception)
    {
        Console.Error.WriteLine($"Could not start P2P listener: {exception.Message}");
        Environment.ExitCode = 1;
        return;
    }
}

var walletService = new WalletService();

var bobwallet = walletService.CreateWallet("Bob");
var alicewallet = walletService.CreateWallet("Alice");
var charliewallet = walletService.CreateWallet("Charlie");

Wallet SelectWallet(string prompt)
{
    Console.WriteLine(prompt);
    Console.WriteLine($"1. Alice ({alicewallet.Address}) - Balance: {blockChainService.GetAvailableBalance(alicewallet.Address)}");
    Console.WriteLine($"2. Bob ({bobwallet.Address}) - Balance: {blockChainService.GetAvailableBalance(bobwallet.Address)}");
    Console.WriteLine($"3. Charlie ({charliewallet.Address}) - Balance: {blockChainService.GetAvailableBalance(charliewallet.Address)}");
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
    Console.WriteLine("Select an option:");
    Console.WriteLine("1. Mine Block");
    Console.WriteLine("2. Add Transaction");
    Console.WriteLine("3. Display Chain");
    Console.WriteLine("4. Display Transactions");
    Console.WriteLine("5. Validate Chain");
    Console.WriteLine("6. Display Wallet Balances");
    Console.WriteLine("7. Address & Key Validation Demo");
    Console.WriteLine("8. Economy Audit");
    Console.WriteLine("9. Check Peers");
    Console.WriteLine("10. Sync Chain");
    Console.WriteLine("0. Exit");

    var enter = Console.ReadLine();
    Console.WriteLine();
    switch (enter)
    {
        case "1":
            var miner = SelectWallet("Who will mine the block (+50 coins + fees)?");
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
                    Console.WriteLine($"Sent block #{block.Index} to {sent} of {peerPorts.Count} configured peers.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            break;
        case "2":
            //blockChainService.Mempool.AddTransaction(transactionService.CreateTransaction(alicewallet.Address, bobwallet.Address, 10, 1, alicewallet));
            var sender = SelectWallet("From:");
            var receiver = SelectWallet(" To:");
            Console.Write("Enter Amount: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                Console.Write("Enter Fee: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal fee))
                {
                    fee = 0;
                }

                try
                {
                    var tx = transactionService.CreateTransaction(sender.Address, receiver.Address, amount, fee, sender);
                    var addResult = blockChainService.TryQueueTransaction(tx);
                    if (!addResult.isValid)
                    {
                        Console.WriteLine($"Error: {addResult.errorMessage}");
                    }
                    else
                    {
                        Console.WriteLine($"Transaction added to Mempool: {sender.Name} -> {receiver.Name} (Amount: {amount}, Fee: {fee})");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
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
            Console.WriteLine("Wallet Balances:");
            Console.WriteLine($"Bob ({bobwallet.Address}): {blockChainService.GetBalance(bobwallet.Address)}");
            Console.WriteLine($"Alice ({alicewallet.Address}): {blockChainService.GetBalance(alicewallet.Address)}");
            Console.WriteLine($"Charlie ({charliewallet.Address}): {blockChainService.GetBalance(charliewallet.Address)}");
            break;
        case "7":
            var validTransaction = transactionService.CreateTransaction(
                alicewallet.Address,
                bobwallet.Address,
                50,
                0,
                alicewallet);
            var validTransactionResult =
                transactionService.ValidateTransaction(validTransaction);

            Console.WriteLine("Valid transaction: Alice -> Bob, signed by Alice.");
            Console.WriteLine($"Accepted? {validTransactionResult.isValid}");

            var forgedTransaction = new Transaction(
                alicewallet.Address,
                bobwallet.Address,
                50,
                bobwallet.PublicKey,
                0);

            forgedTransaction.Signature =
                bobwallet.Sign(forgedTransaction.GetDataToSign());

            Console.WriteLine("Invalid transaction: Alice -> Bob, signed by Bob.");
            var forgedValidation =
                transactionService.ValidateTransaction(forgedTransaction);

            Console.WriteLine($"Accepted? {forgedValidation.isValid}");
            Console.WriteLine($"Reason: {forgedValidation.errorMessage}");

            try
            {
                await blockChainService.AddBlockAsync(
                    new List<Transaction> { forgedTransaction },
                    alicewallet.Address);
                Console.WriteLine("The forged transaction was added. This should not happen.");
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine($"Blockchain rejected forged transaction: {exception.Message}");
            }

            blockChainService.AuditBlockchain();
            break;
        case "8":
            blockChainService.EconomyAudit(new List<Wallet> { alicewallet, bobwallet, charliewallet });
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
            Console.WriteLine(updated ? "Chain synchronized." : "No valid chain with more proof of work received.");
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



