using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class UpdateIslandMassSelectionHandler : PacketHandler<UpdateIslandMassSelectionPacket>
    {
        protected override void Handle(UpdateIslandMassSelectionPacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            var islandMassSelection = routedFrom != null ? 
                MultiplayerCore.connectionManager.PlayersIslandMassSelections[routedFrom.UniversalId] : 
                connection == null ? 
                    MultiplayerCore.connectionManager.HostIslandMassSelection : 
                    MultiplayerCore.socketManager.PlayersIslandMassSelections[connection.UniversalId];
            islandMassSelection.Update(packet.HUDIslandMassSelection);
            islandMassSelection.Selection.Set(packet.IslandSelection);
        }
    }
}
