using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using Game.HUD.QuestArea.PinnedShapes;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class PinChangePacket : IPacket
    {
        public Packet PacketTypeId => Packet.PinChange;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.ReliableOrdered;
        public IPin Pin;
        public bool Remove;

        public PinChangePacket() { }

        public PinChangePacket(IPin pin, bool remove)
        {
            Pin = pin;
            Remove = remove;
        }

        public void Decode(Stream stream)
        {
            using BinaryReader reader = new BinaryReader(stream);
            Remove = reader.ReadBoolean();
            Pin = PinFactory.Deserialize(reader.ReadString());
        }

        public bool Encode(Stream stream)
        {
            using BinaryWriter writer = new BinaryWriter(stream);
            writer.Write(Remove);
            writer.Write(Pin.Serialize());
            return true;
        }
    }
}
