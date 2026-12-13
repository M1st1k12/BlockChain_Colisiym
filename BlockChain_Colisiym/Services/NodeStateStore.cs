using System.Text.Json;
using BlockChain_Colisiym.Models;

namespace BlockChain_Colisiym.Services;

public sealed class NodeStateStore
{
    private readonly string _filePath;

    public NodeStateStore(string dataDirectory)
    {
        Directory.CreateDirectory(dataDirectory);
        _filePath = Path.Combine(dataDirectory, "state.json");
    }

    public NodeState? Load()
    {
        try
        {
            using var stream = File.OpenRead(_filePath);

            return JsonSerializer.Deserialize<NodeState>(stream)
                ?? throw new JsonException("State file contains no node state.");
        }
        catch (FileNotFoundException)
        {
            return null;
        }
    }

    public void Save(NodeState state)
    {
        string temporaryPath = _filePath + ".tmp";

        using (var stream = File.Create(temporaryPath))
        {
            JsonSerializer.Serialize(stream, state);
            stream.Flush(flushToDisk: true);
        }

        File.Move(temporaryPath, _filePath, overwrite: true);
    }
}