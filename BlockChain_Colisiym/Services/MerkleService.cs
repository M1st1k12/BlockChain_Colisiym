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
            var transactionHashes = transactions.Select(HashTransaction).ToList();
            if (transactionHashes.Count == 0)
                return string.Empty;

            while (transactionHashes.Count > 1)
            {
                transactionHashes = BuildNextLevel(transactionHashes);
            }
            return transactionHashes[0];
        }

        public MerkleProof CreateProof(Block block, int transactionIndex)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(transactionIndex);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(transactionIndex, block.Transactions.Count);

            var hashes = block.Transactions.Select(HashTransaction).ToList();
            var steps = new List<MerkleProofStep>();
            int position = transactionIndex;
            while (hashes.Count > 1)
            {
                int sibling = position ^ 1;
                if (sibling < hashes.Count)
                {
                    steps.Add(new MerkleProofStep(hashes[sibling], sibling < position));
                }

                hashes = BuildNextLevel(hashes);
                position /= 2;
            }

            return new MerkleProof(block.Hash, block.Index, transactionIndex,
                block.Transactions[transactionIndex], steps);
        }

        public bool VerifyProof(MerkleProof proof, string expectedRoot, int transactionCount)
        {
            if (proof.Transaction == null || proof.Steps == null ||
                proof.TransactionIndex < 0 || proof.TransactionIndex >= transactionCount)
            {
                return false;
            }

            var hash = HashTransaction(proof.Transaction);
            int position = proof.TransactionIndex;
            int stepIndex = 0;
            for (int width = transactionCount; width > 1; width = width / 2 + width % 2, position /= 2)
            {
                int sibling = position ^ 1;
                if (sibling >= width)
                {
                    continue;
                }

                if (stepIndex >= proof.Steps.Count ||
                    proof.Steps[stepIndex++] is not { Hash: { Length: 64 } } step ||
                    step.IsLeft != (sibling < position) || !step.Hash.All(Uri.IsHexDigit))
                {
                    return false;
                }

                hash = step.IsLeft ? Combine(step.Hash, hash) : Combine(hash, step.Hash);
            }

            return stepIndex == proof.Steps.Count && string.Equals(hash, expectedRoot, StringComparison.Ordinal);
        }

        private List<string> BuildNextLevel(List<string> hashes)
        {
            var next = new List<string>();
            for (int i = 0; i < hashes.Count; i += 2)
            {
                // An unpaired hash moves up by itself.
                next.Add(i + 1 < hashes.Count ? Combine(hashes[i], hashes[i + 1]) : hashes[i]);
            }
            return next;
        }

        private string HashTransaction(Transaction transaction) => _hashingService.ComputeHash(transaction.ToRawString());

        private string Combine(string left, string right) => _hashingService.ComputeHash(left + right);
    }
}
