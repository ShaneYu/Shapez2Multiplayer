using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public interface IPacket
    {
        public Packet PacketTypeId { get; }
        public DeliveryMethod DeliveryMethod { get; }
        public bool Encode(Stream stream);
        public void Decode(Stream stream);
    }
}


