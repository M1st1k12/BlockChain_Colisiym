using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using BlockChain_Colisiym.Models;

namespace BlockChain_Colisiym.Services
{
    public class WalletService
    {
        public Wallet CreateWallet(string name)
        {
            // Генерация пары ключей (публичного и приватного)
            using var ecdsa = ECDsa.Create();
            var privateKey = ecdsa.ExportECPrivateKey(); // Считывание приватного ключа
            var publicKey = ecdsa.ExportSubjectPublicKeyInfo(); // Считывание публичного ключа
            // Генерация адреса на основе публичного ключа
            var address = GetAddress(publicKey); // Сокращение адреса до 10 символов
            return new Wallet(name, address, publicKey, privateKey);
        }

        public Wallet RestoreWallet(WalletState state)
        {
            if (state is null ||
                string.IsNullOrWhiteSpace(state.Name) ||
                string.IsNullOrWhiteSpace(state.Address) ||
                state.PublicKey is not { Length: > 0 } ||
                state.PrivateKey is not { Length: > 0 })
            {
                throw new InvalidDataException("Wallet data is incomplete.");
            }

            using var ecdsa = ECDsa.Create();
            ecdsa.ImportECPrivateKey(state.PrivateKey, out int bytesRead);

            byte[] publicKey = ecdsa.ExportSubjectPublicKeyInfo();
            string address = GetAddress(publicKey);

            if (bytesRead != state.PrivateKey.Length ||
                !publicKey.AsSpan().SequenceEqual(state.PublicKey) ||
                address != state.Address)
            {
                throw new InvalidDataException("Wallet keys and address do not match.");
            }

            return new Wallet(state.Name, address, publicKey, state.PrivateKey.ToArray());
        }

        public string GetAddress(byte[] publicKey)
        {
            byte[] hash = SHA256.Create().ComputeHash(publicKey);
            return Convert.ToHexString(hash).ToLower()[..40];
        }

        public bool VerifySignature(byte[] data, byte[] signature, byte[] publicKey)
        {
            using var ecdsa = ECDsa.Create(); // Создание нового экземпляра ECDsa для проверки подписи
            try
            {
                ecdsa.ImportSubjectPublicKeyInfo(publicKey, out var bytesRead);
                return bytesRead == publicKey.Length && ecdsa.VerifyData(data, signature, HashAlgorithmName.SHA256);
            }
            catch (CryptographicException)
            {
                return false;
            }
        }

        public static bool IsValidAddress(string address)
        {
            // Проверка длины адреса (40 символов для SHA-256 хеша)
            if (address.Length != 40)
                return false;
            // Проверка, содержит ли адрес только шестнадцатеричные символы
            foreach (char c in address)
            {
                if (!Uri.IsHexDigit(c))
                    return false;
            }
            return true;
        }
    }
}
