using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockChain_Colisiym.Models
{
    public class Transaction
    {
        public string Id { get; set; }
        // Отправитель транзакции
        public string From { get; set; }
        // Получатель транзакции
        public string To { get; set; }
        // Сумма транзакции
        public decimal Amount { get; set; }
        // Дата и время создания транзакции
        public DateTime Timestamp { get; set; }

        // Публичный ключ отправителя транзакции
        public byte[] PublicKey { get; set; }

        // Подпись транзакции, созданная отправителем с помощью приватного ключа
        public byte[] Signature { get; set; }

        // Свойство, указывающее, является ли транзакция coinbase (создана как вознаграждение за майнинг блока)
        public bool IsCoinbase { get; set; }

        // Комиссия за транзакцию
        public decimal Fee { get; set; }

        // Конструктор для создания транзакции
        public Transaction(string from, string to, decimal amount)
        {
            Id = Guid.NewGuid().ToString();
            From = from;
            To = to;
            Amount = amount;
            Timestamp = DateTime.Now;
            IsCoinbase = false;
            Fee = 0;
        }

        public Transaction(string from, string to, decimal amount, byte[] publicKey, decimal fee = 0)
        {
            Id = Guid.NewGuid().ToString();
            From = from;
            To = to;
            Amount = amount;
            PublicKey = publicKey;
            Timestamp = DateTime.Now;
            IsCoinbase = false;
            Fee = fee;
        }

        // Статический метод для создания coinbase транзакции, используемой для вознаграждения майнера за добавление нового блока в блокчейн
        public static Transaction CreateCoinbaseTransaction(string minerAddress, decimal amount)
        {
            var tx = new Transaction("COINBASE", minerAddress, amount, null, 0);
            tx.IsCoinbase = true;
            return tx;
        }

        // Метод для получения строкового представления транзакции в виде "Id|From|To|Amount|Fee|Timestamp"
        public string ToRawString()
        {
            return $"{Id}|{From}|{To}|{Amount}|{Fee}|{Timestamp}";
        }

        // Метод для получения строкового представления транзакции
        public override string ToString()
        {
            return $"Transaction ID: {Id}, From: {From}, To: {To}, Amount: {Amount}, Fee: {Fee}, Timestamp: {Timestamp}";
        }

        // Метод для получения данных транзакции в виде массива байтов, которые будут подписаны отправителем
        public byte[] GetDataToSign()
        {
            string dataToSign = $"{From}|{To}|{Amount}|{Fee}|{Timestamp}";
            return Encoding.UTF8.GetBytes(dataToSign);
        }
    }
}
