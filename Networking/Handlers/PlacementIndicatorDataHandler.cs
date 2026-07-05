using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class PlacementIndicatorDataHandler : PacketHandler<PlacementIndicatorDataPacket>
    {
        protected override void Handle(PlacementIndicatorDataPacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            var drawer = routedFrom != null ? MultiplayerCore.connectionManager.PlayersDrawers[routedFrom.UniversalId] : connection == null ? MultiplayerCore.connectionManager.HostDrawer : MultiplayerCore.socketManager.PlayersDrawers[connection.UniversalId];
            drawer.OnPlacementDataChanged(packet.PlacementData, packet.PlacementInputHolder);
            drawer.HasData = Encoding.PlacementInputHolderInputInfo.GetValue(packet.PlacementInputHolder) != null;
        }
    }
}
