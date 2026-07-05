using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System.IO;
using Unity.Mathematics;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class CursorPacket : IPacket
    {
        public Packet PacketTypeId => Packet.Cursor;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.Unreliable;
        public float3 Position { get; set; }
        public CursorHoverState State { get; set; }

        public CursorPacket() { }

        public CursorPacket(float3 position, CursorHoverState state)
        {
            Position = position;
            State = state;
        }

        public void Decode(Stream stream)
        {
            using BinaryReader reader = new BinaryReader(stream);
            Position = Encoding.DecodeFloat3(stream);
            State = (CursorHoverState)stream.ReadByte();
        }

        public bool Encode(Stream stream)
        {
            using BinaryWriter writer = new BinaryWriter(stream);
            Encoding.Encode(Position, stream);
            stream.WriteByte((byte)State);
            return true;
        }
    }
}
