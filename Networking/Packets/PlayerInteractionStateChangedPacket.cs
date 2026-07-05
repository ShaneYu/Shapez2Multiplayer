using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class PlayerInteractionStateChangedPacket : IPacket
    {
        public Packet PacketTypeId => Packet.PlayerInteractionStateChanged;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.ReliableOrdered;
        public PlayerInteractionState State;

        public PlayerInteractionStateChangedPacket() { }

        public PlayerInteractionStateChangedPacket(PlayerInteractionState state)
        {
            State = state;
        }

        public void Decode(Stream stream)
        {
            State = (PlayerInteractionState)stream.ReadByte();
        }

        public bool Encode(Stream stream)
        {
            stream.WriteByte((byte)State);
            return true;
        }
    }
}
