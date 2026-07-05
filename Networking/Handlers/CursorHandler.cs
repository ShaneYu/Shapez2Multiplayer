using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class CursorHandler : PacketHandler<CursorPacket>
    {
        protected override void Handle(CursorPacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            var cursor = routedFrom != null ? 
                HUDMultiplayerCursors.Instance.GetOrAddCursor(routedFrom) : 
                connection == null ? 
                    HUDMultiplayerCursors.Instance.GetOrAddHostCursor() : 
                    HUDMultiplayerCursors.Instance.GetOrAddCursor(connection.Identity);
            cursor.SetWorldPosition(packet.Position);
            cursor.UpdateImageFromState(packet.State);
        }
    }
}
