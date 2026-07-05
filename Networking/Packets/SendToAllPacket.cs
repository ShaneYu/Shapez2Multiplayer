using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class SendToAllPacket : IPacket
    {
        public Packet PacketTypeId => Packets.Packet.SendToAll;
        public DeliveryMethod DeliveryMethod => Packet?.DeliveryMethod ?? DeliveryMethod.ReliableOrdered;
        public IPacket Packet { get; set; }
        public byte[]? PacketData;

        public SendToAllPacket() { }

        public SendToAllPacket(IPacket packet)
        {
            Packet = packet;
        }

        public SendToAllPacket(byte[] packet)
        {
            PacketData = packet;
        }

        public void Decode(Stream stream)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                stream.CopyTo(ms);
                Packet = PacketExtensions.Decode(ms.ToArray());
            }
        }

        public bool Encode(Stream stream)
        {
            if (PacketData != null)
            {
                stream.Write(PacketData);
                return true;
            }
            var data = PacketExtensions.Encode(Packet);
            if (data == null) return false;
            stream.Write(data);
            return true;
        }
    }
}
