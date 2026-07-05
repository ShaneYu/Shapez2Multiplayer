using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using Game.Core.Coordinates;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class UpdateBuildingConfigurationPacket : IPacket
    {
        public Packet PacketTypeId => Packet.UpdateBuildingConfiguration;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.ReliableOrdered;
        public GlobalTileCoordinate TileCoordinate { get; set; }
        public IBuildingConfiguration BuildingConfiguration { get; set; } = null!;
        public byte[] RemainingData { get; set; } = null!;

        public UpdateBuildingConfigurationPacket() { }

        public UpdateBuildingConfigurationPacket(GlobalTileCoordinate tileCoordinate, IBuildingConfiguration buildingConfiguration)
        {
            TileCoordinate = tileCoordinate;
            BuildingConfiguration = buildingConfiguration;
        }

        public void Decode(Stream stream)
        {
            using var reader = new BinaryReader(stream);
            TileCoordinate = Encoding.DecodeGlobalTileCoordinate(stream);
            RemainingData = reader.ReadBytes((int)(stream.Length - stream.Position));
        }

        public bool Encode(Stream stream)
        {
            var serializationVisitor = new BinarySerializationVisitor(true, false, Savegame.CurrentVersion, stream, Shapez2Multiplayer.GameSessionOrchestrator.DataSerializers, Shapez2Multiplayer.logger);
            Encoding.Encode(TileCoordinate, stream);
            BuildingConfiguration.Sync(serializationVisitor);
            return true;
        }
    }
}
