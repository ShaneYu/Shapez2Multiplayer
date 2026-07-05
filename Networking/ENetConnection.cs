using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using ENet;
using K4os.Compression.LZ4;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;
using System;
using System.Collections.Generic;

namespace Shapez2Multiplayer.Networking
{
    public class ENetConnection : IConnection, IEquatable<ENetConnection>
    {
        public Peer Peer;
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

        public ENetConnection(Peer peer)
        {
            Peer = peer;
            _identity = new PlayerIdentity
            {
                Id = Id,
                UniversalId = UniversalId
            };
        }

        public bool Host { get; }

        public ENetConnection(Peer peer, bool host)
        {
            Peer = peer;
            Host = host;
            if (host) UniversalId = 0;
            _identity = new PlayerIdentity
            {
                Id = Id,
                UniversalId = UniversalId
            };
        }

        public uint Id
        {
            get => Peer.ID;
        }

        public uint UniversalId { get; } = MultiplayerCore.CurrentUniversalId++;
        public string Name => NameCache.GetValueOrDefault(Id, $"Player {UniversalId}");
        public int Ping => (int)Peer.RoundTripTime;

        public void Close()
        {
            Peer.Disconnect(0);
        }

        // ENet flushes automatically in its service loop; no explicit flush needed.
        public bool Flush() => true;

        public bool Send(byte[] data, Packets.Packet type, DeliveryMethod deliveryMethod)
        {
            var compressed = LZ4Pickler.Pickle(data);

            if (compressed.Length > ChunkedPacket.ChunkThreshold)
            {
                Shapez2Multiplayer.logger.Warning.Log($"Packet too large, sending as chunked");
                ChunkedPacket.Send(compressed, this, type);
                return true;
            }

            var packet = new ENet.Packet();
            var flags = PacketFlags.None;
            byte channel = 0;

            if (deliveryMethod == DeliveryMethod.ReliableOrdered)
            {
                flags = PacketFlags.Reliable;
                channel = 1;
            }

            packet.Create(compressed, flags);

            return Peer.Send(channel, ref packet);
        }

        public static implicit operator Peer(ENetConnection connection) => connection.Peer;

        public bool Equals(IConnection? other)
        {
            return other is ENetConnection connection && Equals(connection);
        }

        public bool Equals(ENetConnection? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return Id == other.Id;
        }

        public override bool Equals(object obj)
        {
            return obj is ENetConnection connection && Equals(connection);
        }

        public override int GetHashCode()
        {
            return (int)Id;
        }

        public static bool operator ==(ENetConnection? left, ENetConnection? right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (left is null) return false;
            return left.Equals(right);
        }

        public static bool operator !=(ENetConnection? left, ENetConnection? right) => !(left == right);
    }
}
