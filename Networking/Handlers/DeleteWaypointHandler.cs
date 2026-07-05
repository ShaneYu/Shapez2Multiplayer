using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;
using System.Linq;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class DeleteWaypointHandler : PacketHandler<DeleteWaypointPacket>
    {
        protected override void Handle(DeleteWaypointPacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            IPlayerWaypoint? waypoint = Shapez2Multiplayer.PlayerWaypoints.Cast<IPlayerWaypoint?>().FirstOrDefault(w => w.UID == packet.UID);
            if (waypoint == null) return;
            Shapez2Multiplayer.IgnoreWaypointEvents = true;
            Shapez2Multiplayer.PlayerWaypoints.DeleteWaypoint(waypoint);
            Shapez2Multiplayer.IgnoreWaypointEvents = false;
        }
    }
}
