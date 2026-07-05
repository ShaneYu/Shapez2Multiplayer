using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;
using Shapez2Multiplayer.Networking;
using Core.Localization;
using System.Linq;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class FinishedConnectingHandler : PacketHandler<FinishedConnectingPacket>
    {
        protected override void Handle(FinishedConnectingPacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            if (connection == null)
            {
                Shapez2Multiplayer.logger.Warning.Log("FinishedConnectingPacket Received From Host");
                return;
            }
            if (MultiplayerCore.socketManager != null)
            {
                MultiplayerCore.socketManager.Connecting.Remove(connection);
                if (MultiplayerCore.socketManager.Connecting.Count == 0)
                {
                    MultiplayerCore.socketManager.SendToAll(new PausePacket(false));
                    PacketDispatcher.Dispatch(new PausePacket(false), null);
                    PlacementIndicatorDataPacket.SentToAllConnections = false;
                    MultiplayerCore.socketManager.ForceUpdateCursor();
                    MultiplayerCore.socketManager.PingUpdateTimer = float.MaxValue;
                }
                else
                {
                    var pausedText = new CombinedText("multiplayer.paused-dialog.description-waitingforplayer".T(), new RawText("\n" + string.Join(", ", MultiplayerCore.socketManager.Connecting.Select(c => c.Name))));
                    MultiplayerCore.socketManager.SendToAllExcept(new PausePacket(true, pausedText), MultiplayerCore.socketManager.Connecting);
                    PacketDispatcher.Dispatch(new PausePacket(true, pausedText), null);
                }
            }
        }
    }
}
