using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;
using Shapez2Multiplayer.Networking;
using Core.Localization;
using System.Collections.Generic;
using System.Linq;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class PlayerInfoHandler : PacketHandler<PlayerInfoPacket>
    {
        protected override void Handle(PlayerInfoPacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            if (connection is ENetConnection eNetConnection)
            {
                ENetConnection.NameCache[eNetConnection.Id] = packet.Name;
                if (MultiplayerCore.socketManager != null)
                {
                    MultiplayerCore.socketManager.SendToAll(new UpdateConnectionInfoPacket(new List<PlayerIdentity>() { eNetConnection.Identity }, new List<uint>()));
                    if (MultiplayerCore.socketManager.Connecting.Contains(eNetConnection))
                    {
                        var pausedText = new CombinedText("multiplayer.paused-dialog.description-waitingforplayer".T(), new RawText("\n" + string.Join(", ", MultiplayerCore.socketManager.Connecting.Select(c => c.Name))));
                        MultiplayerCore.socketManager.SendToAllExcept(new PausePacket(true, pausedText), MultiplayerCore.socketManager.Connecting);
                        PacketDispatcher.Dispatch(new PausePacket(true, pausedText), null);
                    }
                }
            }
        }
    }
}
