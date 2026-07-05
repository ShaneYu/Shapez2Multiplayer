using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Networking.Handlers;
using Shapez2Multiplayer.Core.Models;
using System.Collections.Generic;

namespace Shapez2Multiplayer.Networking
{
    public static class PacketDispatcher
    {
        private static readonly Dictionary<Packet, IPacketHandler> _handlers = new Dictionary<Packet, IPacketHandler>();

        static PacketDispatcher()
        {
            RegisterHandlers();
        }

        private static void RegisterHandlers()
        {
            _handlers[Packet.Savegame] = new SavegameHandler();
            _handlers[Packet.PlayerAction] = new PlayerActionHandler();
            _handlers[Packet.SendToAll] = new SendToAllHandler();
            _handlers[Packet.Pause] = new PauseHandler();
            _handlers[Packet.FinishedConnecting] = new FinishedConnectingHandler();
            _handlers[Packet.PlayerInfo] = new PlayerInfoHandler();
            _handlers[Packet.DisconnectReason] = new DisconnectReasonHandler();
            _handlers[Packet.UpdateConnectionInfo] = new UpdateConnectionInfoHandler();
            _handlers[Packet.SyncResearchManager] = new SyncResearchManagerHandler();
            _handlers[Packet.PinChange] = new PinChangeHandler();
            _handlers[Packet.PlacementIndicatorData] = new PlacementIndicatorDataHandler();
            _handlers[Packet.UniversalID] = new UniversalIDHandler();
            _handlers[Packet.UpdateBuildingMassSelection] = new UpdateBuildingMassSelectionHandler();
            _handlers[Packet.UpdateIslandMassSelection] = new UpdateIslandMassSelectionHandler();
            _handlers[Packet.Chunked] = new ChunkedHandler();
            _handlers[Packet.Cursor] = new CursorHandler();
            _handlers[Packet.LevelUpPlayerLevelGoal] = new LevelUpPlayerLevelGoalHandler();
            _handlers[Packet.ViewportPropertyChanged] = new ViewportPropertyChangedHandler();
            _handlers[Packet.PlayerInteractionStateChanged] = new PlayerInteractionStateChangedHandler();
            _handlers[Packet.UpdateBuildingConfiguration] = new UpdateBuildingConfigurationHandler();
            _handlers[Packet.UpdateWaypoint] = new UpdateWaypointHandler();
            _handlers[Packet.DeleteWaypoint] = new DeleteWaypointHandler();
        }

        public static void Dispatch(IPacket packet, IConnection? connection, PlayerIdentity? routedFrom = null)
        {
            if (_handlers.TryGetValue(packet.PacketTypeId, out var handler))
            {
                handler.Handle(packet, connection, routedFrom);
            }
            else
            {
                Shapez2Multiplayer.logger.Warning.Log($"No handler registered for packet type: {packet.PacketTypeId}");
            }
        }
    }
}
