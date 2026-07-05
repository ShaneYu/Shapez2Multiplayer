using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class PlayerInfoPacket : IPacket
    {
        public Packet PacketTypeId => Packet.PlayerInfo;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.ReliableOrdered;
        public string Name { get; set; } = string.Empty;

        public PlayerInfoPacket() { }

        public PlayerInfoPacket(string name)
        {
            Name = name;
        }

        public void Decode(Stream stream)
        {
            using BinaryReader reader = new BinaryReader(stream);
            Name = reader.ReadString();
        }

        public bool Encode(Stream stream)
        {
            using BinaryWriter writer = new BinaryWriter(stream);
            writer.Write(Name);
            return true;
        }
    }
}