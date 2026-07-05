using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class ViewportPropertyChangedPacket : IPacket
    {
        public Packet PacketTypeId => Packet.ViewportPropertyChanged;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.Unreliable;
        public short IslandLayer;
        public short BuildingLayer;
        public bool ShowAllBuildingLayers;
        public bool ShowAllIslandLayers;

        public ViewportPropertyChangedPacket() { }

        public ViewportPropertyChangedPacket(short islandLayer, short buildingLayer, bool showAllBuildingLayers, bool showAllIslandLayers)
        {
            IslandLayer = islandLayer;
            BuildingLayer = buildingLayer;
            ShowAllBuildingLayers = showAllBuildingLayers;
            ShowAllIslandLayers = showAllIslandLayers;
        }

        public void Decode(Stream stream)
        {
            using BinaryReader reader = new BinaryReader(stream);
            IslandLayer = reader.ReadInt16();
            BuildingLayer = reader.ReadInt16();
            ShowAllBuildingLayers = reader.ReadBoolean();
            ShowAllIslandLayers = reader.ReadBoolean();
        }

        public bool Encode(Stream stream)
        {
            using BinaryWriter writer = new BinaryWriter(stream);
            writer.Write(IslandLayer);
            writer.Write(BuildingLayer);
            writer.Write(ShowAllBuildingLayers);
            writer.Write(ShowAllIslandLayers);
            return true;
        }
    }
}
