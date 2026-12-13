namespace BlockChain_Colisiym.Models;

public enum TransactionStatus
{
    NotFound,
    Pending,
    Confirmed
}

public sealed record TransactionLookup(Transaction? Transaction, Block? Block, int Confirmations)
{
    public TransactionStatus Status => Block != null ? TransactionStatus.Confirmed
        : Transaction != null ? TransactionStatus.Pending : TransactionStatus.NotFound;
}

public sealed record MerkleProofStep(string Hash, bool IsLeft);

public sealed record MerkleProof(
    string BlockHash,
    int BlockIndex,
    int TransactionIndex,
    Transaction Transaction,
    List<MerkleProofStep> Steps);

public sealed record MerkleProofResponse(TransactionStatus Status, MerkleProof? Proof);

public enum MerkleProofVerification
{
    Valid,
    InvalidProof,
    BlockNotFound,
    InvalidLocalChain
}
