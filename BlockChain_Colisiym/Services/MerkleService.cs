using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlockChain_Colisiym.Models;

namespace BlockChain_Colisiym.Services
{
    public class MerkleService
    {
        private readonly HashingService _hashingService = new HashingService();

        public string ComputeMerkleRoot(List<Transaction> transactions)
        {
            var transactionHashes = transactions.Select(t => _hashingService.ComputeHash(t.ToRawString())).ToList(); // Расчет хешей транзакций
            if (transactionHashes.Count == 0)
                return string.Empty;

            while (transactionHashes.Count > 1)
            {
                var newLevel = new List<string>();
                for (int i = 0; i < transactionHashes.Count; i += 2)
                {
                    if (i + 1 < transactionHashes.Count)
                    {
                        // Объединяем два хеша и вычисляем их хеш
                        var combinedHash = _hashingService.ComputeHash(transactionHashes[i] + transactionHashes[i + 1]);
                        newLevel.Add(combinedHash);
                    }
                    else
                    {
                        // Если количество хешей нечетное, дублируем последний хеш
                        newLevel.Add(transactionHashes[i]);
                    }
                }
                transactionHashes = newLevel;
            }
            return transactionHashes[0]; // Возвращаем корень дерева Меркла
        }
    }
}
