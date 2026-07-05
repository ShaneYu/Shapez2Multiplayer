using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class ViewportPropertyChangedHandler : PacketHandler<ViewportPropertyChangedPacket>
    {
        protected override void Handle(ViewportPropertyChangedPacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            HUDCursor? cursor = null;
            if (routedFrom != null)
            {
                HUDMultiplayerCursors.Instance.TryGetCursor(routedFrom, out cursor);
            }
            else if (connection == null)
            {
                cursor = HUDMultiplayerCursors.Instance.HostCursor;
            }
            else
            {
                HUDMultiplayerCursors.Instance.TryGetCursor(connection.Identity, out cursor);
            }
            if (cursor == null) return;
            cursor.ViewportIslandLayer = packet.IslandLayer;
            cursor.ViewportBuildingLayer = packet.BuildingLayer;
            cursor.ViewportShowAllBuildingLayers = packet.ShowAllBuildingLayers;
            cursor.ViewportShowAllIslandLayers = packet.ShowAllIslandLayers;
        }
    }
}
