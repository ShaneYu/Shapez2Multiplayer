using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class DisconnectReasonPacket : IPacket
    {
        public Packet PacketTypeId => Packet.DisconnectReason;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.ReliableOrdered;
        public MultiplayerCore.DisconnectReason DisconnectReason { get; set; }

        public DisconnectReasonPacket() { }

        public DisconnectReasonPacket(MultiplayerCore.DisconnectReason reason)
        {
            DisconnectReason = reason;
        }

        public void Decode(Stream stream)
        {
            DisconnectReason = (MultiplayerCore.DisconnectReason)stream.ReadByte();
        }

        public bool Encode(Stream stream)
        {
            stream.WriteByte((byte)DisconnectReason);
            return true;
        }
    }
}
