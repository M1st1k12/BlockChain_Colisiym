using BlockChain_Colisiym.Models;

namespace BlockChain_Colisiym.Services
{
    public class MerkleService
    {
        private readonly HashingService _hashingService = new HashingService();
        public readonly record struct ProofStep(string SiblingHash, bool SiblingIsLeft);

        public string ComputeMerkleRoot(List<Transaction> transactions)
        {
            var level = transactions.Select(HashTransaction).ToList();
            if (level.Count == 0)
                return string.Empty;

            while (level.Count > 1)
                level = BuildNextLevel(level);

            return level[0];
        }

        public IReadOnlyList<ProofStep> BuildProof(IReadOnlyList<Transaction> transactions, int position)
        {
            if (position < 0 || position >= transactions.Count)
                throw new ArgumentOutOfRangeException(nameof(position));

            var level = transactions.Select(HashTransaction).ToList();
            var proof = new List<ProofStep>();

            while (level.Count > 1)
            {
                int sibling = position % 2 == 0 ? position + 1 : position - 1;
                if (sibling < level.Count)
                    proof.Add(new ProofStep(level[sibling], sibling < position));

                level = BuildNextLevel(level);
                position /= 2;
            }

            return proof;
        }

        public bool VerifyProof(Transaction transaction, IReadOnlyList<ProofStep> proof, string expectedRoot)
        {
            var hash = HashTransaction(transaction);
            foreach (var step in proof)
            {
                hash = step.SiblingIsLeft
                    ? HashPair(step.SiblingHash, hash)
                    : HashPair(hash, step.SiblingHash);
            }

            return hash == expectedRoot;
        }

        private List<string> BuildNextLevel(List<string> level)
        {
            var parents = new List<string>();
            for (int index = 0; index < level.Count; index += 2)
            {
                // A node without a sibling moves up unchanged.
                parents.Add(index + 1 < level.Count
                    ? HashPair(level[index], level[index + 1])
                    : level[index]);
            }

            return parents;
        }

        private string HashTransaction(Transaction transaction) => _hashingService.ComputeHash(transaction.ToRawString());

        private string HashPair(string left, string right) => _hashingService.ComputeHash(left + right);
    }
}
