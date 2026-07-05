using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;
using System.IO;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class UpdateBuildingConfigurationHandler : PacketHandler<UpdateBuildingConfigurationPacket>
    {
        protected override void Handle(UpdateBuildingConfigurationPacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            if (Shapez2Multiplayer.MapModel.TryGetBuilding(packet.TileCoordinate, out var building))
            {
                using var memoryStream = new MemoryStream(packet.RemainingData);
                var serializationVisitor = new BinarySerializationVisitor(false, false, Savegame.CurrentVersion, memoryStream, Shapez2Multiplayer.GameSessionOrchestrator.DataSerializers, Shapez2Multiplayer.logger);
                building.Configuration.Sync(serializationVisitor);
            }
        }
    }
}
