using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class FinishedConnectingPacket : IPacket
    {
        public Packet PacketTypeId => Packet.FinishedConnecting;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.ReliableOrdered;

        public FinishedConnectingPacket() { }

        public void Decode(Stream stream)
        {
        }

        public bool Encode(Stream stream)
        {
            return true;
        }
    }
}
