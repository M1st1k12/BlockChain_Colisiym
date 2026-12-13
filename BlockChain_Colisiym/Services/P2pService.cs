using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading.Channels;
using BlockChain_Colisiym.Models;

namespace BlockChain_Colisiym.Services;

public sealed class P2pService : IAsyncDisposable
{
    private const int MaxMessageBytes = 1024 * 1024;
    private static readonly TimeSpan ConnectionTimeout = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan PingTimeout = TimeSpan.FromSeconds(3);
    private readonly BlockChain _blockChain;
    private readonly TcpListener _listener;
    private readonly int _port;
    private readonly HashSet<IPAddress> _localAddresses;
    private readonly HashSet<PeerState> _peers = new();
    private readonly Channel<NetworkMessage> _relay = Channel.CreateUnbounded<NetworkMessage>(
        new UnboundedChannelOptions { SingleReader = true, SingleWriter = true });
    private readonly CancellationTokenSource _shutdown = new();
    private Task? _listenTask;
    private Task? _relayTask;

    public event Action? PeersChanged;

    public P2pService(BlockChain blockChain, int port)
    {
        _blockChain = blockChain;
        _port = port;
        _listener = new TcpListener(IPAddress.IPv6Any, port);
        _listener.Server.DualMode = true;
        _localAddresses = NetworkInterface.GetAllNetworkInterfaces()
            .SelectMany(network => network.GetIPProperties().UnicastAddresses)
            .Select(address => NormalizeAddress(address.Address))
            .ToHashSet();
    }

    public void StartListening()
    {
        _listener.Start();
        _listenTask ??= ListenAsync(_shutdown.Token);
        _relayTask ??= RelayAsync(_shutdown.Token);
    }

    public bool AddPeer(string host, int port)
    {
        if (port is < 1 or > 65535 || !IPAddress.TryParse(host, out var address))
        {
            return false;
        }

        address = NormalizeAddress(address);
        if (address.Equals(IPAddress.Any) || address.Equals(IPAddress.IPv6Any) ||
            (port == _port && (IPAddress.IsLoopback(address) || _localAddresses.Contains(address))))
        {
            return false;
        }

        lock (_peers)
        {
            if (!_peers.Add(new PeerState(address.ToString(), port)))
            {
                return false;
            }
        }

        PeersChanged?.Invoke();
        return true;
    }

    private static IPAddress NormalizeAddress(IPAddress address)
    {
        var normalized = address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address;
        return IPAddress.IsLoopback(normalized) ? IPAddress.Loopback : normalized;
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
            if (await TrySendToPeerAsync(type, data, peer))
            {
                sent++;
            }
        }

        return sent;
    }

    private async Task<bool> TrySendToPeerAsync<T>(string type, T data, PeerState peer)
    {
        try
        {
            await SendMessageAsync(type, data, peer.Host, peer.Port);
            return true;
        }
        catch (Exception exception) when (exception is IOException or SocketException or OperationCanceledException)
        {
            Console.WriteLine($"Could not send message to {peer.Host}:{peer.Port}: {exception.Message}");
            return false;
        }
    }

    private async Task RelayAsync(CancellationToken cancellationToken)
    {
        try
        {
            await foreach (var message in _relay.Reader.ReadAllAsync(cancellationToken))
            {
                await Task.WhenAll(GetPeers().Select(peer => TrySendToPeerAsync(message.Type, message.Data, peer)));
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
    }

    public async Task JoinNetworkAsync()
    {
        var announced = new HashSet<PeerState>();
        var reachable = new List<PeerState>();
        while (!_shutdown.IsCancellationRequested)
        {
            var peers = GetPeers().Where(announced.Add).ToArray();
            if (peers.Length == 0)
            {
                break;
            }

            var replies = await Task.WhenAll(peers.Select(async peer =>
                (Peer: peer, Answered: await RequestAsync(NetworkMessage.HelloType, _port, peer, NetworkMessage.PeersType))));
            reachable.AddRange(replies.Where(reply => reply.Answered).Select(reply => reply.Peer));
        }

        await SyncChainAsync(reachable);
        await SyncMempoolAsync(reachable);
    }

    public async Task<(string Host, int Port, double? RoundTripMs)[]> CheckPeersAsync()
    {
        return await Task.WhenAll(GetPeers().Select(async peer =>
            (peer.Host, peer.Port, RoundTripMs: await PingPeerAsync(peer.Host, peer.Port))));
    }

    public Task<bool> SyncChainAsync() => SyncChainAsync(GetPeers());

    private async Task<bool> SyncChainAsync(IEnumerable<PeerState> peers)
    {
        var results = await Task.WhenAll(peers.Select(peer =>
            RequestAsync<object?>(NetworkMessage.GetChainType, null, peer, NetworkMessage.ChainType)));
        return results.Any(updated => updated);
    }

    public Task SyncMempoolAsync() => SyncMempoolAsync(GetPeers());

    private Task SyncMempoolAsync(IEnumerable<PeerState> peers)
    {
        return Task.WhenAll(peers.Select(peer =>
            RequestAsync<object?>(NetworkMessage.GetMempoolType, null, peer, NetworkMessage.MempoolType)));
    }

    public async Task<MerkleProofResponse?> RequestMerkleProofAsync(string transactionId, PeerState peer)
    {
        MerkleProofResponse? response = null;
        try
        {
            await SendAsync(NetworkMessage.GetMerkleProofType, transactionId, peer.Host, peer.Port,
                ConnectionTimeout, NetworkMessage.MerkleProofType,
                data => response = data.Deserialize<MerkleProofResponse>());
        }
        catch (Exception exception) when (exception is IOException or SocketException or JsonException or OperationCanceledException)
        {
            Console.WriteLine($"Could not request proof from {peer.Host}:{peer.Port}: {exception.Message}");
        }

        return response;
    }

    private async Task<bool> RequestAsync<T>(string type, T data, PeerState peer, string expectedReply)
    {
        try
        {
            var elapsed = await SendAsync(type, data, peer.Host, peer.Port, ConnectionTimeout, expectedReply);
            return elapsed.HasValue;
        }
        catch (Exception exception) when (exception is IOException or SocketException or JsonException or OperationCanceledException)
        {
            Console.WriteLine($"Could not send {type} to {peer.Host}:{peer.Port}: {exception.Message}");
            return false;
        }
    }

    public PeerState[] GetPeers()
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
        string type, T data, string host, int port, TimeSpan duration, string? expectedReply = null,
        Action<JsonElement>? captureReply = null)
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
            await ProcessMessage(reply, stream, timeout.Token, isReply: true, captureReply: captureReply)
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
                    var remote = (IPEndPoint)client.Client.RemoteEndPoint!;
                    await ProcessMessage(message, stream, timeout.Token, remoteAddress: NormalizeAddress(remote.Address));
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
        NetworkMessage message, NetworkStream stream, CancellationToken cancellationToken,
        bool isReply = false, IPAddress? remoteAddress = null, Action<JsonElement>? captureReply = null)
    {
        switch (message.Type)
        {
            case NetworkMessage.BlockType:
                var block = message.Data.Deserialize<Block>();
                if (block != null && _blockChain.TryAddBlock(block))
                {
                    Console.WriteLine($"Received block #{block.Index} from peer.");
                    _relay.Writer.TryWrite(message);
                }
                else
                {
                    Console.WriteLine("Peer block rejected.");
                }
                break;
            case NetworkMessage.TransactionType:
                var transaction = message.Data.Deserialize<Transaction>();
                if (transaction != null && _blockChain.TryQueueTransaction(transaction).isValid)
                {
                    Console.WriteLine($"Received transaction {transaction.Id} from peer.");
                    _relay.Writer.TryWrite(message);
                }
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
            case NetworkMessage.HelloType:
                if (remoteAddress != null && message.Data.ValueKind == JsonValueKind.Number &&
                    message.Data.TryGetInt32(out int port) && port is >= 1 and <= 65535)
                {
                    AddPeer(remoteAddress.ToString(), port);
                    var peers = GetPeers().Where(peer => IPAddress.IsLoopback(remoteAddress) ||
                        !IPAddress.IsLoopback(IPAddress.Parse(peer.Host)));
                    await stream.WriteAsync(SerializeMessage(NetworkMessage.PeersType, peers), cancellationToken);
                }
                break;
            case NetworkMessage.PeersType:
                if (isReply && message.Data.Deserialize<List<PeerState?>>() is { } discovered)
                {
                    foreach (var peer in discovered)
                    {
                        if (peer != null)
                        {
                            AddPeer(peer.Host, peer.Port);
                        }
                    }
                    return true;
                }
                break;
            case NetworkMessage.GetMempoolType:
                await stream.WriteAsync(
                    SerializeMessage(NetworkMessage.MempoolType, _blockChain.GetPendingTransactions()), cancellationToken);
                break;
            case NetworkMessage.MempoolType:
                if (isReply && message.Data.Deserialize<List<Transaction?>>() is { } pending)
                {
                    foreach (var tx in pending)
                    {
                        if (tx != null)
                        {
                            _blockChain.TryQueueTransaction(tx);
                        }
                    }
                    return true;
                }
                break;
            case NetworkMessage.GetMerkleProofType:
                if (message.Data.ValueKind == JsonValueKind.String &&
                    message.Data.GetString() is { } transactionId && !string.IsNullOrWhiteSpace(transactionId))
                {
                    await stream.WriteAsync(
                        SerializeMessage(NetworkMessage.MerkleProofType, _blockChain.GetTransactionProof(transactionId)),
                        cancellationToken);
                }
                break;
            case NetworkMessage.MerkleProofType:
                if (isReply && captureReply != null)
                {
                    captureReply(message.Data);
                    return true;
                }
                break;
            default:
                Console.WriteLine("Unknown peer message type.");
                break;
        }

        return false;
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
        if (_relayTask != null)
        {
            await _relayTask;
        }
        _listener.Stop();
        _shutdown.Dispose();
    }
}
