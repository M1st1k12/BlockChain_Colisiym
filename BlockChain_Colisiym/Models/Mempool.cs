using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlockChain_Colisiym.Services;

namespace BlockChain_Colisiym.Models
{
    public class Mempool
    {
        // Коллекция для хранения транзакций, которые еще не были добавлены в блок
        private readonly List<Transaction> _transactions;
        // Сервис для работы с транзакциями, используемый для проверки валидности транзакций перед добавлением их в мемпул
        private readonly TransactionService _transactionService;

        public Mempool(TransactionService transactionService)
        {
            _transactions = new List<Transaction>();
            _transactionService = transactionService;
        }

        // Количество транзакций в мемпуле
        public int Count => _transactions.Count;

        // Возвращает список транзакций в мемпуле в виде IReadOnlyList, чтобы предотвратить изменение коллекции извне
        public IReadOnlyList<Transaction> Pending => _transactions.AsReadOnly();

        // Метод для добавления транзакции в мемпул
        public (bool isValid, string errorMessage) AddTransaction(Transaction transaction)
        {
            // Проверка валидности транзакции перед добавлением ее в мемпул
            var validationResult = _transactionService.ValidateTransaction(transaction);
            if (!validationResult.isValid)
            {
                return (false, validationResult.errorMessage);
            }
            if (_transactions.Any(t => t.Id == transaction.Id))
            {
                return (false, "Transaction already exists in the mempool.");
            }
            // Добавление транзакции в мемпул
            _transactions.Add(transaction);
            return (true, null);
        }

        // Метод для получения определенного количества транзакций из мемпула без их удаления (сначала с наибольшей комиссией)
        public List<Transaction> PeekTransactions(int max)
        {
            return _transactions.OrderByDescending(order => order.Fee).Take(max).ToList();
        }

        // Справедливий вибір транзакцій (Round-Robin по відправниках)
        public List<Transaction> PeekFairTransactions(int maxCount)
        {
            var selected = new List<Transaction>();
            if (maxCount <= 0 || Pending == null || !Pending.Any())
                return selected;

            var senderQueues = new Dictionary<string, Queue<Transaction>>(StringComparer.OrdinalIgnoreCase);
            var senderOrder = new List<string>();

            foreach (var tx in Pending)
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
            _transactions.RemoveAll(t => idsToRemove.Contains(t.Id));
        }
    }
}
