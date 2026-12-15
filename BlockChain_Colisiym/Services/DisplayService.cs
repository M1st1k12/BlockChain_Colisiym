using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlockChain_Colisiym.Models;

namespace BlockChain_Colisiym.Services
{
    public class DisplayService
    {
        public void DisplayChain(BlockChain blockChain)
        {
            foreach (var block in blockChain.Chain)
            {
                Console.WriteLine($"Index: {block.Index}");
                Console.WriteLine($"Hash: {block.Hash}");
                Console.WriteLine($"MerkleRoot: {block.MerkleRoot}");
                Console.WriteLine($"Author: {block.Author}");
                Console.WriteLine("Transaction:");
                foreach (var transaction in block.Transactions)
                {
                    Console.WriteLine($"\t{transaction}");
                }
                Console.WriteLine($"Previous Hash: {block.PreviousHash}");
                Console.WriteLine($"Timestamp: {block.TimeStamp}");
                Console.WriteLine($"DifficultyAtMining: {block.DifficultyMining}");
                Console.WriteLine($"Nonce: {block.Nonce}");
                Console.WriteLine($"Mining Duration: {block.MiningDuration} seconds");
                Console.WriteLine(new string('-', 44));
            }
        }

        public void DisplayTransactions(List<Transaction> transactions)
        {
            foreach (var transaction in transactions)
            {
                Console.WriteLine(transaction);
            }
        }

        public void DisplayMempool(Mempool mempool)
        {
            Console.WriteLine("Pending Transactions in Mempool:");
            foreach (var (transaction, waitTime) in mempool.GetPendingWithWaitTimes())
            {
                Console.WriteLine($"Transaction {transaction.Id}: From {transaction.From} To {transaction.To} Amount {transaction.Amount} Fee {transaction.Fee} Waiting {waitTime.TotalSeconds:F2} s");
            }
            Console.WriteLine($"Expired transactions removed (total): {mempool.ExpiredTransactionCount}");
        }

        // Выводит все транзакции, где этот кошелек принимал участие
        public void PrintTransactionHistory(BlockChain blockchain, Wallet wallet)
        {
            Console.WriteLine($"Transaction history for {wallet.Name} ({wallet.Address}):");
            bool found = false;

            foreach (var block in blockchain.Chain)
            {
                foreach (var tx in block.Transactions)
                {
                    if (tx.From == wallet.Address || tx.To == wallet.Address)
                    {
                        Console.WriteLine($"[Block #{block.Index}] {tx}");
                        found = true;
                    }
                }
            }

            if (!found)
            {
                Console.WriteLine("No transactions found for this wallet.");
            }
        }
    }
}
