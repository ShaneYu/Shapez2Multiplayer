using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using System.IO;
using System.Text;

namespace Shapez2Multiplayer.Core.Models
{
    public class PlayerIdentity
    {
        public uint Id { get; set; }
        public uint UniversalId { get; set; }
        public string? Name { get; set; }
        public int Ping { get; set; }

        public PlayerIdentity()
        {
        }

        public PlayerIdentity(uint id, uint universalId, string? name, int ping)
        {
            Id = id;
            UniversalId = universalId;
            Name = name;
            Ping = ping;
        }

        public void Encode(Stream stream)
        {
            using BinaryWriter writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, true);
            writer.Write(Id);
            writer.Write(UniversalId);
            writer.Write(Name != null);
            if (Name != null) writer.Write(Name);
            writer.Write(Ping);
        }

        public static PlayerIdentity Decode(Stream stream)
        {
            using BinaryReader reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
            PlayerIdentity identity = new PlayerIdentity();
            identity.Id = reader.ReadUInt32();
            identity.UniversalId = reader.ReadUInt32();
            if (reader.ReadBoolean())
            {
                identity.Name = reader.ReadString();
            }
            else
            {
                identity.Name = null;
            }
            identity.Ping = reader.ReadInt32();
            return identity;
        }

        public void Update(Stream stream)
        {
            using BinaryReader reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
            Id = reader.ReadUInt32();
            UniversalId = reader.ReadUInt32();
            if (reader.ReadBoolean())
            {
                Name = reader.ReadString();
            }
            else
            {
                Name = null;
            }
            Ping = reader.ReadInt32();
        }

        public void Update(PlayerIdentity other)
        {
            Id = other.Id;
            UniversalId = other.UniversalId;
            Name = other.Name;
            Ping = other.Ping;
        }

        public override bool Equals(object? obj)
        {
            return obj is PlayerIdentity other && UniversalId == other.UniversalId;
        }

        public override int GetHashCode()
        {
            return (int)UniversalId;
        }

        public static bool operator ==(PlayerIdentity? left, PlayerIdentity? right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (left is null) return false;
            return left.Equals(right);
        }

        public static bool operator !=(PlayerIdentity? left, PlayerIdentity? right) => !(left == right);
    }
}
