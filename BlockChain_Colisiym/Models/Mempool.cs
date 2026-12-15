using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using BlockChain_Colisiym.Services;

namespace BlockChain_Colisiym.Models
{
    public class Mempool
    {
        private static readonly TimeSpan TransactionLifetime = TimeSpan.FromSeconds(60);
        private sealed record Entry(Transaction Transaction, long AddedAt);

        // Коллекция для хранения транзакций, которые еще не были добавлены в блок
        private readonly List<Entry> _entries = new();
        // Сервис для работы с транзакциями, используемый для проверки валидности транзакций перед добавлением их в мемпул
        private readonly TransactionService _transactionService;

        public Mempool(TransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        // Количество транзакций в мемпуле
        public int Count
        {
            get
            {
                RemoveExpiredTransactions(Stopwatch.GetTimestamp());
                return _entries.Count;
            }
        }

        public int ExpiredTransactionCount { get; private set; }

        // Возвращает список транзакций в мемпуле в виде IReadOnlyList, чтобы предотвратить изменение коллекции извне
        public IReadOnlyList<Transaction> Pending
        {
            get
            {
                RemoveExpiredTransactions(Stopwatch.GetTimestamp());
                return _entries.Select(entry => entry.Transaction).ToList().AsReadOnly();
            }
        }

        public IReadOnlyList<(Transaction Transaction, TimeSpan WaitTime)> GetPendingWithWaitTimes()
        {
            var now = Stopwatch.GetTimestamp();
            RemoveExpiredTransactions(now);
            return _entries.Select(entry =>
                (entry.Transaction, Stopwatch.GetElapsedTime(entry.AddedAt, now))).ToList();
        }

        private void RemoveExpiredTransactions(long now)
        {
            ExpiredTransactionCount += _entries.RemoveAll(entry =>
                Stopwatch.GetElapsedTime(entry.AddedAt, now) > TransactionLifetime);
        }

        // Метод для добавления транзакции в мемпул
        public (bool isValid, string errorMessage) AddTransaction(Transaction transaction, List<Block>? chain = null)
        {
            RemoveExpiredTransactions(Stopwatch.GetTimestamp());

            // Проверка валидности транзакции перед добавлением ее в мемпул
            var validationResult = chain == null
                ? _transactionService.ValidateTransaction(transaction)
                : _transactionService.ValidateBalance(transaction, chain, _entries.Select(entry => entry.Transaction).ToList());
            if (!validationResult.isValid)
            {
                return (false, validationResult.errorMessage);
            }
            if (_entries.Any(entry => entry.Transaction.Id == transaction.Id))
            {
                return (false, "Transaction already exists in the mempool.");
            }
            // Добавление транзакции в мемпул
            _entries.Add(new Entry(transaction, Stopwatch.GetTimestamp()));
            return (true, string.Empty);
        }

        // Метод для получения определенного количества транзакций из мемпула без их удаления (сначала с наибольшей комиссией)
        public List<Transaction> PeekTransactions(int max)
        {
            return Pending.OrderByDescending(transaction => transaction.Fee).Take(max).ToList();
        }

        // Справедливий вибір транзакцій (Round-Robin по відправниках)
        public List<Transaction> PeekFairTransactions(int maxCount)
        {
            var selected = new List<Transaction>();
            var pending = Pending;
            if (maxCount <= 0 || pending.Count == 0)
                return selected;

            var senderQueues = new Dictionary<string, Queue<Transaction>>(StringComparer.OrdinalIgnoreCase);
            var senderOrder = new List<string>();

            foreach (var tx in pending)
            {
                if (tx == null) continue;
                string senderKey = tx.From.Trim();

                if (!senderQueues.TryGetValue(senderKey, out var queue))
                {
                    queue = new Queue<Transaction>();
                    senderQueues[senderKey] = queue;
                    senderOrder.Add(senderKey);
                }

                queue.Enqueue(tx);
            }

            bool addedInPass;
            do
            {
                addedInPass = false;

                foreach (var sender in senderOrder)
                {
                    if (selected.Count >= maxCount)
                        break;

                    var queue = senderQueues[sender];
                    if (queue.Count > 0)
                    {
                        selected.Add(queue.Dequeue());
                        addedInPass = true;
                    }
                }
            } while (addedInPass && selected.Count < maxCount);

            return selected;
        }

        // Метод для удаления транзакций из мемпула после того, как они были добавлены в блок
        public void RemoveTransactions(List<Transaction> transactions)
        {
            var idsToRemove = new HashSet<string>(transactions.Select(t => t.Id));
            _entries.RemoveAll(entry => idsToRemove.Contains(entry.Transaction.Id));
        }
    }
}
