using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;
using System.Linq;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class PlayerActionHandler : PacketHandler<PlayerActionPacket>
    {
        protected override void Handle(PlayerActionPacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            var action = packet.PlayerAction;
            if (action == null) return;
#if DEBUG
            Shapez2Multiplayer.DebugLastAction = action;
#endif
            Shapez2Multiplayer.WaitingActions.Add(action);
            if ((action is ResearchUpgradePlayerAction || action is LevelUpLinearUpgradePlayerAction) && connection != null)
            {
                if (!Shapez2Multiplayer.PlayerActions.TryScheduleAction(action))
                {
                    Shapez2Multiplayer.logger.Warning.Log("Action Failed, Likely Desync");
                    Shapez2Multiplayer.WaitingActions.Remove(action);
                    MultiplayerCore.socketManager.SendToAll(new SyncResearchManagerPacket(Shapez2Multiplayer.Research));
                }
            }
            if (action is ActionModifyBuildings actionModifyBuildings)
            {
                foreach (var delete in actionModifyBuildings.Data.Delete)
                {
                    Shapez2Multiplayer.GameSessionOrchestrator.LocalPlayer.InteractionState.BuildingSelection.Remove(Shapez2Multiplayer.GameSessionOrchestrator.LocalPlayer.InteractionState.BuildingSelection.Where(b => b.Id == delete.BuildingId));
                }
            }
            else if (action is ActionModifyIsland actionModifyIsland)
            {
                foreach (var delete in actionModifyIsland.Data.Delete)
                {
                    Shapez2Multiplayer.GameSessionOrchestrator.LocalPlayer.InteractionState.BuildingSelection.Remove(Shapez2Multiplayer.GameSessionOrchestrator.LocalPlayer.InteractionState.BuildingSelection.Where(b => b.Island.Id == delete.IslandId));
                    Shapez2Multiplayer.GameSessionOrchestrator.LocalPlayer.InteractionState.IslandSelection.Remove(Shapez2Multiplayer.GameSessionOrchestrator.LocalPlayer.InteractionState.IslandSelection.Where(i => i.Id == delete.IslandId));
                }
            }
            if (!Shapez2Multiplayer.PlayerActions.TryScheduleActionNoDetection(action))
            {
                Shapez2Multiplayer.logger.Warning.Log("Action Failed, Likely Desync");
                Shapez2Multiplayer.WaitingActions.Remove(action);
            }
        }
    }
}
