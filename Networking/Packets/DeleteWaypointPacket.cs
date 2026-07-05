using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class DeleteWaypointPacket : IPacket
    {
        public Packet PacketTypeId => Packet.DeleteWaypoint;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.ReliableOrdered;
        public string UID { get; set; } = string.Empty;

        public DeleteWaypointPacket() { }

        public DeleteWaypointPacket(string UID)
        {
            this.UID = UID;
        }

        public DeleteWaypointPacket(IPlayerWaypoint waypoint)
        {
            UID = waypoint.UID;
        }

        public bool Encode(Stream stream)
        {
            using BinaryWriter writer = new BinaryWriter(stream);
            writer.Write(UID);
            return true;
        }

        public void Decode(Stream stream)
        {
            using BinaryReader reader = new BinaryReader(stream);
            UID = reader.ReadString();
        }
    }
}
