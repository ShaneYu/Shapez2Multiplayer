using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class UpdateWaypointPacket : IPacket
    {
        public Packet PacketTypeId => Packet.UpdateWaypoint;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.ReliableOrdered;
        public PlayerWaypoint Waypoint { get; set; } = null!;

        public UpdateWaypointPacket() { }

        public UpdateWaypointPacket(IPlayerWaypoint waypoint)
        {
            Waypoint = (PlayerWaypoint)waypoint;
        }

        public bool Encode(Stream stream)
        {
            using BinaryWriter writer = new BinaryWriter(stream);
            writer.Write(Waypoint.Name);
            writer.Write(Waypoint.ShapeIconKey);
            writer.Write(Waypoint.UID);
            writer.Write(Waypoint.PositionX);
            writer.Write(Waypoint.PositionY);
            writer.Write(Waypoint.Zoom);
            writer.Write(Waypoint.Angle);
            writer.Write(Waypoint.BuildingLayer);
            writer.Write(Waypoint.IslandLayer);
            writer.Write(Waypoint.RotationDegrees);
            return true;
        }

        public void Decode(Stream stream)
        {
            using BinaryReader reader = new BinaryReader(stream);
            Waypoint = new PlayerWaypoint()
            {
                Name = reader.ReadString(),
                ShapeIconKey = reader.ReadString(),
                UID = reader.ReadString(),
                PositionX = reader.ReadDouble(),
                PositionY = reader.ReadDouble(),
                Zoom = reader.ReadSingle(),
                Angle = reader.ReadSingle(),
                BuildingLayer = reader.ReadInt16(),
                IslandLayer = reader.ReadInt16(),
                RotationDegrees = reader.ReadSingle(),
            };
        }
    }
}
