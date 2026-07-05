using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;
using System.Linq;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class UpdateWaypointHandler : PacketHandler<UpdateWaypointPacket>
    {
        protected override void Handle(UpdateWaypointPacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            PlayerWaypoint? modifyWaypoint = (PlayerWaypoint?)Shapez2Multiplayer.PlayerWaypoints.Waypoints.Cast<IPlayerWaypoint?>().FirstOrDefault(w => w.UID == packet.Waypoint.UID);
            if (modifyWaypoint == null)
            {
                Shapez2Multiplayer.IgnoreWaypointEvents = true;
                Shapez2Multiplayer.PlayerWaypoints.Add(packet.Waypoint);
                Shapez2Multiplayer.IgnoreWaypointEvents = false;
            }
            else
            {
                Shapez2Multiplayer.IgnoreWaypointEvents = true;
                Shapez2Multiplayer.PlayerWaypoints.ChangeWaypoint(modifyWaypoint, packet.Waypoint.Name, packet.Waypoint.ShapeIconKey, packet.Waypoint);
                Shapez2Multiplayer.IgnoreWaypointEvents = false;
            }
        }
    }
}
