using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class UniversalIDHandler : PacketHandler<UniversalIDPacket>
    {
        protected override void Handle(UniversalIDPacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            if (MultiplayerCore.connectionManager != null)
            {
                MultiplayerCore.connectionManager.UniversalId = packet.UniversalId;
            }
        }
    }
}
