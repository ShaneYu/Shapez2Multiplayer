using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class UniversalIDPacket : IPacket
    {
        public Packet PacketTypeId => Packet.UniversalID;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.ReliableOrdered;
        public uint UniversalId;

        public UniversalIDPacket()
        {
        }

        public UniversalIDPacket(uint universalId)
        {
            UniversalId = universalId;
        }

        public void Decode(Stream stream)
        {
            using BinaryReader reader = new BinaryReader(stream);
            UniversalId = reader.ReadUInt32();
        }

        public bool Encode(Stream stream)
        {
            using BinaryWriter writer = new BinaryWriter(stream);
            writer.Write(UniversalId);
            return true;
        }
    }
}
