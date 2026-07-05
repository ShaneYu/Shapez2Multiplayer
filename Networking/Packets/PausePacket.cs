using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using Core.Localization;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class PausePacket : IPacket
    {
        public Packet PacketTypeId => Packet.Pause;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.ReliableOrdered;
        public bool Pause { get; set; }
        public IText? PauseReason { get; set; }

        public PausePacket() { }

        public PausePacket(bool pause)
        {
            Pause = pause;
        }

        public PausePacket(bool pause, IText? reason)
        {
            Pause = pause;
            PauseReason = reason;
        }

        public void Decode(Stream stream)
        {
            using BinaryReader reader = new BinaryReader(stream);
            Pause = reader.ReadBoolean();
            if (reader.ReadBoolean()) PauseReason = Encoding.DecodeText(stream);
        }

        public bool Encode(Stream stream)
        {
            using BinaryWriter writer = new BinaryWriter(stream);
            writer.Write(Pause);
            writer.Write(PauseReason != null);
            if (PauseReason != null) Encoding.Encode(PauseReason, stream);
            return true;
        }
    }
}
