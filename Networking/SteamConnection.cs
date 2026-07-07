using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using K4os.Compression.LZ4;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;
using Steamworks.Data;
using System.Collections.Generic;

namespace Shapez2Multiplayer.Networking
{
  public class SteamConnection : IConnection
  {
    public Connection Connection;
    public static readonly Dictionary<uint, string> NameCache = new Dictionary<uint, string>();
    private readonly PlayerIdentity _identity;

    public PlayerIdentity Identity
    {
      get
      {
        _identity.Ping = Ping;
        _identity.Name = Name;
        return _identity;
      }
    }

    public SteamConnection(Connection connection, bool host = false)
    {
      Connection = connection;
      UniversalId = host ? 0 : MultiplayerCore.CurrentUniversalId++;
      _identity = new PlayerIdentity
      {
        Id = Id,
        UniversalId = UniversalId
      };
    }

    public uint Id
    {
      get => Connection.Id;
      set => Connection.Id = value;
    }

    public uint UniversalId { get; }
    public int Ping => Connection.QuickStatus().Ping;

    public string Name => NameCache.GetValueOrDefault(Id, $"Player {UniversalId}");

    public void Close()
    {
      Connection.Close();
    }

    public bool Flush()
    {
      // Forces Steam to transmit all queued outgoing messages immediately,
      // freeing send buffer space. Essential when chunked sends overflow the buffer.
      return Connection.Flush() == Steamworks.Result.OK;
    }

    public bool Send(byte[] data, Packet type, DeliveryMethod deliveryMethod)
    {
      var compressed = LZ4Pickler.Pickle(data);

      if (compressed.Length > ChunkedPacket.ChunkThreshold)
      {
        Shapez2Multiplayer.logger.Warning.Log($"Packet too large ({compressed.Length} bytes), sending as chunked");
        ChunkedPacket.Send(compressed, this, type);
        return true;
      }

      var sendFlags = deliveryMethod == DeliveryMethod.Unreliable ? SendType.Unreliable : SendType.Reliable;
      var result = Connection.SendMessage(compressed, sendFlags);

      if (result == Steamworks.Result.LimitExceeded)
      {
        // Send buffer full – caller should back off and retry
        Shapez2Multiplayer.logger.Warning.Log($"Steam send buffer full (LimitExceeded) for packet type {type}");
        return false;
      }

      if (result != Steamworks.Result.OK)
      {
        Shapez2Multiplayer.logger.Warning.Log($"Failed to send steam packet type {type} with error {result}");
        return false;
      }

      return true;
    }

    public static implicit operator Connection(SteamConnection connection) => connection.Connection;

    public bool Equals(IConnection? other)
    {
      return other is SteamConnection connection && Equals(connection);
    }

    public bool Equals(SteamConnection? other)
    {
      if (ReferenceEquals(null, other)) return false;
      if (ReferenceEquals(this, other)) return true;
      return Connection == other.Connection;
    }

    public override bool Equals(object obj)
    {
      return obj is SteamConnection connection && Equals(connection);
    }

    public override int GetHashCode()
    {
      return Connection.GetHashCode();
    }

    public static bool operator ==(SteamConnection? left, SteamConnection? right)
    {
      if (ReferenceEquals(left, right)) return true;
      if (left is null) return false;
      return left.Equals(right);
    }

    public static bool operator !=(SteamConnection? left, SteamConnection? right) => !(left == right);
  }
}
