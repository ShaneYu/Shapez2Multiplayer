using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class SavegamePacket : IPacket
    {
        public Packet PacketTypeId => Packet.Savegame;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.ReliableOrdered;
        public IReadOnlyDictionary<string, byte[]> Savegame { set; private get; } = null!;
        public string Uid { get; set; } = string.Empty;
        public MemoryStream SavegameEncoded { private set; get; } = null!;

        public SavegamePacket() { }

        public SavegamePacket(IReadOnlyDictionary<string, byte[]> savegame, string uid)
        {
            Savegame = savegame;
            Uid = uid;
        }

        public void Decode(Stream stream)
        {
            int UidLength = stream.ReadByte();
            byte[] UidBytes = new byte[UidLength];
            stream.Read(UidBytes, 0, UidLength);
            Uid = System.Text.Encoding.UTF8.GetString(UidBytes);
            Shapez2Multiplayer.logger.Info?.Log($"Received savegame packet with Uid: {Uid}");
            SavegameEncoded = new MemoryStream();
            stream.CopyTo(SavegameEncoded);
        }

        public bool Encode(Stream stream)
        {
            var UidBytes = System.Text.Encoding.UTF8.GetBytes(Uid);
            stream.WriteByte((byte)UidBytes.Length);
            stream.Write(UidBytes);
            Shapez2Multiplayer.WriteToStream(stream, Savegame);
            return true;
        }
    }
}
