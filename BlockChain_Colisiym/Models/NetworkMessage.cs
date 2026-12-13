using System.Text.Json;

namespace BlockChain_Colisiym.Models;

public sealed class NetworkMessage
{
    public const string BlockType = "Block";
    public const string PingType = "PING";
    public const string PongType = "PONG";
    public const string GetChainType = "GET_CHAIN";
    public const string ChainType = "CHAIN";
    public const string HelloType = "HELLO";
    public const string PeersType = "PEERS";
    public const string TransactionType = "TRANSACTION";
    public const string GetMempoolType = "GET_MEMPOOL";
    public const string MempoolType = "MEMPOOL";
    public const string GetMerkleProofType = "GET_MERKLE_PROOF";
    public const string MerkleProofType = "MERKLE_PROOF";

    public required string Type { get; init; }
    public required JsonElement Data { get; init; }
}
