using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System.Collections.Generic;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class UpdateConnectionInfoPacket : IPacket
    {
        public Packet PacketTypeId => Packet.UpdateConnectionInfo;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.ReliableOrdered;
        public List<PlayerIdentity> UpdateConnections = new List<PlayerIdentity>();
        public List<uint> DeleteConnections = new List<uint>();

        public UpdateConnectionInfoPacket() { }

        public UpdateConnectionInfoPacket(List<PlayerIdentity> updateConnections, List<uint> deleteConnections)
        {
            UpdateConnections = updateConnections;
            DeleteConnections = deleteConnections;
        }

        public void Decode(Stream stream)
        {
            using BinaryReader reader = new BinaryReader(stream);
            var length = reader.ReadInt32();
            for (int i = 0; i < length; i++)
            {
                UpdateConnections.Add(PlayerIdentity.Decode(stream));
            }
            length = reader.ReadInt32();
            for (int i = 0; i < length; i++)
            {
                DeleteConnections.Add(reader.ReadUInt32());
            }
        }

        public bool Encode(Stream stream)
        {
            using BinaryWriter writer = new BinaryWriter(stream);
            writer.Write(UpdateConnections.Count);
            foreach (var connectionInfo in UpdateConnections)
            {
                connectionInfo.Encode(stream);
            }
            writer.Write(DeleteConnections.Count);
            foreach (var connectionId in DeleteConnections)
            {
                writer.Write(connectionId);
            }
            return true;
        }
    }
}
