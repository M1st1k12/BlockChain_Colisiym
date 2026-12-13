using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockChain_Colisiym.Models;

public sealed record WalletState(
    string Name,
    string Address,
    byte[] PublicKey,
    byte[] PrivateKey);

public sealed record PeerState(string Host, int Port);

public sealed record NodeState(
    List<Block> Chain,
    List<Transaction> Pending,
    List<WalletState> Wallets,
    string? ActiveWalletAddress,
    List<PeerState> Peers);
