using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class UpdateBuildingMassSelectionHandler : PacketHandler<UpdateBuildingMassSelectionPacket>
    {
        protected override void Handle(UpdateBuildingMassSelectionPacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            var buildingMassSelection = routedFrom != null ? 
                MultiplayerCore.connectionManager.PlayersBuildingMassSelections[routedFrom.UniversalId] : 
                connection == null ? 
                    MultiplayerCore.connectionManager.HostBuildingMassSelection : 
                    MultiplayerCore.socketManager.PlayersBuildingMassSelections[connection.UniversalId];
            buildingMassSelection.Update(packet.HUDBuildingMassSelection);
            buildingMassSelection.Selection.Set(packet.BuildingSelection);
        }
    }
}
