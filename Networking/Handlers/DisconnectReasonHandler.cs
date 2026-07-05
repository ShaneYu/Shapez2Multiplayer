using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class DisconnectReasonHandler : PacketHandler<DisconnectReasonPacket>
    {
        protected override void Handle(DisconnectReasonPacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            if (MultiplayerCore.Client && MultiplayerCore.connectionManager != null)
            {
                MultiplayerCore.connectionManager.RecievedDisconnectReason = packet.DisconnectReason;
            }
        }
    }
}
