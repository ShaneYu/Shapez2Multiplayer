using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System.Collections.Generic;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class UpdateIslandMassSelectionPacket : IPacket
    {
        public Packet PacketTypeId => Packet.UpdateIslandMassSelection;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.Unreliable;
        public HUDIslandMassSelection HUDIslandMassSelection = null!;
        public List<IslandModel> IslandSelection = null!;

        public UpdateIslandMassSelectionPacket() { }

        public UpdateIslandMassSelectionPacket(HUDIslandMassSelection hudIslandMassSelection, List<IslandModel> islandSelection)
        {
            HUDIslandMassSelection = hudIslandMassSelection;
            IslandSelection = islandSelection;
        }

        public void Decode(Stream stream)
        {
            Encoding.serializationVisitor = new BinarySerializationVisitor(false, false, Savegame.CurrentVersion, stream, Shapez2Multiplayer.GameSessionOrchestrator.DataSerializers, Shapez2Multiplayer.logger);
            using BinaryReader reader = new BinaryReader(stream);
            HUDIslandMassSelection = Encoding.DecodeHUDIslandMassSelection(stream);
            IslandSelection = new List<IslandModel>();
            var count = reader.ReadInt32();
            for (int i = 0; i < count; i++)
            {
                if (Shapez2Multiplayer.MapModel.TryGetIsland(Encoding.DecodeGlobalChunkCoordinate(stream), out IslandModel island))
                {
                    IslandSelection.Add(island);
                }
            }
        }

        public bool Encode(Stream stream)
        {
            Encoding.serializationVisitor = new BinarySerializationVisitor(true, false, Savegame.CurrentVersion, stream, Shapez2Multiplayer.GameSessionOrchestrator.DataSerializers, Shapez2Multiplayer.logger);
            using BinaryWriter writer = new BinaryWriter(stream);
            Encoding.Encode(HUDIslandMassSelection, stream);
            writer.Write(IslandSelection.Count);
            foreach (var island in IslandSelection)
            {
                Encoding.Encode(island.Position, stream);
            }
            return true;
        }
    }
}
