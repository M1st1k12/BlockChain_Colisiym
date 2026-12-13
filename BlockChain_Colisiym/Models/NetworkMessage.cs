using System.Text.Json;

namespace BlockChain_Colisiym.Models;

public sealed class NetworkMessage
{
    public const string BlockType = "Block";
    public const string PingType = "PING";
    public const string PongType = "PONG";
    public const string GetChainType = "GET_CHAIN";
    public const string ChainType = "CHAIN";

    public required string Type { get; init; }
    public required JsonElement Data { get; init; }
}
