using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System.Collections.Generic;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class UpdateBuildingMassSelectionPacket : IPacket
    {
        public Packet PacketTypeId => Packet.UpdateBuildingMassSelection;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.Unreliable;
        public HUDBuildingMassSelection HUDBuildingMassSelection = null!;
        public List<BuildingModel> BuildingSelection = null!;

        public UpdateBuildingMassSelectionPacket() { }

        public UpdateBuildingMassSelectionPacket(HUDBuildingMassSelection hudBuildingMassSelection, List<BuildingModel> buildingSelection)
        {
            HUDBuildingMassSelection = hudBuildingMassSelection;
            BuildingSelection = buildingSelection;
        }

        public void Decode(Stream stream)
        {
            Encoding.serializationVisitor = new BinarySerializationVisitor(false, false, Savegame.CurrentVersion, stream, Shapez2Multiplayer.GameSessionOrchestrator.DataSerializers, Shapez2Multiplayer.logger);
            using BinaryReader reader = new BinaryReader(stream);
            HUDBuildingMassSelection = Encoding.DecodeHUDBuildingMassSelection(stream);
            BuildingSelection = new List<BuildingModel>();
            var count = reader.ReadInt32();
            for (int i = 0; i < count; i++)
            {
                if (Shapez2Multiplayer.MapModel.TryGetBuilding(Encoding.DecodeGlobalTileCoordinate(stream), out BuildingModel building))
                {
                    BuildingSelection.Add(building);
                }
            }
        }

        public bool Encode(Stream stream)
        {
            Encoding.serializationVisitor = new BinarySerializationVisitor(true, false, Savegame.CurrentVersion, stream, Shapez2Multiplayer.GameSessionOrchestrator.DataSerializers, Shapez2Multiplayer.logger);
            using BinaryWriter writer = new BinaryWriter(stream);
            Encoding.Encode(HUDBuildingMassSelection, stream);
            writer.Write(BuildingSelection.Count);
            foreach (var building in BuildingSelection)
            {
                Encoding.Encode(building.Tile_G, stream);
            }
            return true;
        }
    }
}
