using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;
using Shapez2Multiplayer.Networking;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class SendToAllHandler : PacketHandler<SendToAllPacket>
    {
        protected override void Handle(SendToAllPacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            if (MultiplayerCore.socketManager != null)
            {
                MultiplayerCore.socketManager.SendToAllExcept(packet.Packet, connection);
            }
            if (packet.Packet != null)
            {
                PacketDispatcher.Dispatch(packet.Packet, connection, routedFrom);
            }
        }
    }
}
