using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using BlockChain_Colisiym.Models;

namespace BlockChain_Colisiym.Services;

public sealed class P2pService : IAsyncDisposable
{
    private const int MaxMessageBytes = 1024 * 1024;
    private static readonly TimeSpan ConnectionTimeout = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan PingTimeout = TimeSpan.FromSeconds(3);
    private readonly BlockChain _blockChain;
    private readonly TcpListener _listener;
    private readonly HashSet<(string Host, int Port)> _peers = new();
    private readonly CancellationTokenSource _shutdown = new();
    private Task? _listenTask;

    public P2pService(BlockChain blockChain, int port)
    {
        _blockChain = blockChain;
        _listener = new TcpListener(IPAddress.Loopback, port);
    }

    public void StartListening()
    {
        _listener.Start();
        _listenTask ??= ListenAsync(_shutdown.Token);
    }

    public void AddPeer(string host, int port)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(host);
        ArgumentOutOfRangeException.ThrowIfLessThan(port, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(port, 65535);
        lock (_peers)
        {
            _peers.Add((host.Trim(), port));
        }
    }

    public Task SendMessageAsync<T>(string type, T data, string host, int port)
    {
        return SendAsync(type, data, host, port, ConnectionTimeout);
    }

    public async Task<int> SendBroadcastAsync<T>(string type, T data)
    {
        int sent = 0;
        foreach (var peer in GetPeers())
        {
            try
            {
                await SendMessageAsync(type, data, peer.Host, peer.Port);
                sent++;
            }
            catch (Exception exception) when (exception is IOException or SocketException or OperationCanceledException)
            {
                Console.WriteLine($"Could not send message to {peer.Host}:{peer.Port}: {exception.Message}");
            }
        }

        return sent;
    }

    public async Task<(string Host, int Port, double? RoundTripMs)[]> CheckPeersAsync()
    {
        return await Task.WhenAll(GetPeers().Select(async peer =>
            (peer.Host, peer.Port, RoundTripMs: await PingPeerAsync(peer.Host, peer.Port))));
    }

    public async Task<bool> SyncChainAsync()
    {
        bool updated = false;
        foreach (var (host, port) in GetPeers())
        {
            try
            {
                var elapsed = await SendAsync<object?>(
                    NetworkMessage.GetChainType, null, host, port, ConnectionTimeout, NetworkMessage.ChainType);
                updated |= elapsed.HasValue;
            }
            catch (Exception exception) when (exception is IOException or SocketException or JsonException or OperationCanceledException)
            {
                Console.WriteLine($"Could not sync with {host}:{port}: {exception.Message}");
            }
        }

        return updated;
    }

    private (string Host, int Port)[] GetPeers()
    {
        lock (_peers)
        {
            return _peers.ToArray();
        }
    }

    private async Task<double?> PingPeerAsync(string host, int port)
    {
        try
        {
            return await SendAsync<object?>(
                NetworkMessage.PingType, null, host, port, PingTimeout, NetworkMessage.PongType);
        }
        catch (Exception exception) when (exception is IOException or SocketException or JsonException or OperationCanceledException)
        {
            return null;
        }
    }

    private static byte[] SerializeMessage<T>(string type, T data)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        var message = new NetworkMessage { Type = type, Data = JsonSerializer.SerializeToElement(data) };
        var bytes = JsonSerializer.SerializeToUtf8Bytes(message);
        if (bytes.Length > MaxMessageBytes)
        {
            throw new IOException("The message exceeds the network message size limit.");
        }

        return bytes;
    }

    private async Task<double?> SendAsync<T>(
        string type, T data, string host, int port, TimeSpan duration, string? expectedReply = null)
    {
        var request = SerializeMessage(type, data);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(_shutdown.Token);
        timeout.CancelAfter(duration);
        using var client = new TcpClient();
        await client.ConnectAsync(host, port, timeout.Token);
        await using var stream = client.GetStream();
        long startedAt = Stopwatch.GetTimestamp();
        await stream.WriteAsync(request, timeout.Token);
        if (expectedReply == null)
        {
            return null;
        }

        // End the request frame while keeping the read side open for the reply.
        client.Client.Shutdown(SocketShutdown.Send);
        var reply = await ReadMessageAsync(stream, timeout.Token);
        double elapsed = Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds;
        return reply != null && reply.Type == expectedReply &&
            await ProcessMessage(reply, stream, timeout.Token, isReply: true)
            ? elapsed
            : null;
    }

    private async Task ListenAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                using var client = await _listener.AcceptTcpClientAsync(cancellationToken);
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeout.CancelAfter(ConnectionTimeout);
                await using var stream = client.GetStream();
                var message = await ReadMessageAsync(stream, timeout.Token);
                if (message != null)
                {
                    await ProcessMessage(message, stream, timeout.Token);
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception) when (exception is IOException or SocketException or JsonException or OperationCanceledException)
            {
                Console.WriteLine($"Could not receive peer message: {exception.Message}");
            }
        }
    }

    private async Task<bool> ProcessMessage(
        NetworkMessage message, NetworkStream stream, CancellationToken cancellationToken, bool isReply = false)
    {
        switch (message.Type)
        {
            case NetworkMessage.BlockType:
                HandleBlock(message.Data);
                break;
            case NetworkMessage.PingType:
                await stream.WriteAsync(SerializeMessage(NetworkMessage.PongType, message.Data), cancellationToken);
                break;
            case NetworkMessage.PongType:
                return isReply;
            case NetworkMessage.GetChainType:
                await stream.WriteAsync(
                    SerializeMessage(NetworkMessage.ChainType, _blockChain.GetChainSnapshot()), cancellationToken);
                break;
            case NetworkMessage.ChainType:
                return isReply && _blockChain.TryReplaceChain(message.Data.Deserialize<List<Block>>());
            default:
                Console.WriteLine("Unknown peer message type.");
                break;
        }

        return false;
    }

    private void HandleBlock(JsonElement data)
    {
        var block = data.Deserialize<Block>();
        if (block != null && _blockChain.TryAddBlock(block))
        {
            Console.WriteLine($"Received block #{block.Index} from peer.");
        }
        else
        {
            Console.WriteLine("Peer block rejected.");
        }
    }

    private static async Task<NetworkMessage?> ReadMessageAsync(NetworkStream stream, CancellationToken cancellationToken)
    {
        using var message = new MemoryStream();
        var buffer = new byte[8192];
        int count;
        while ((count = await stream.ReadAsync(buffer, cancellationToken)) > 0)
        {
            if (message.Length + count > MaxMessageBytes)
            {
                throw new IOException("The message exceeds the network message size limit.");
            }
            message.Write(buffer, 0, count);
        }

        return message.Length == 0
            ? null
            : JsonSerializer.Deserialize<NetworkMessage>(message.GetBuffer().AsSpan(0, (int)message.Length));
    }

    public async ValueTask DisposeAsync()
    {
        _shutdown.Cancel();
        if (_listenTask != null)
        {
            await _listenTask;
        }
        _listener.Stop();
        _shutdown.Dispose();
    }
}
