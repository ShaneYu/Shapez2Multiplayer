using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class LevelUpPlayerLevelGoalHandler : PacketHandler<LevelUpPlayerLevelGoalPacket>
    {
        protected override void Handle(LevelUpPlayerLevelGoalPacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            if (connection == null)
            {
                Shapez2Multiplayer.logger.Error.Log("LevelUpPlayerLevelGoalPacket should only be received on host");
            }
            if (!Shapez2Multiplayer.Research.PlayerLevelGoals.TryLevelUp(packet.PlayerLevelGoalId))
            {
                Shapez2Multiplayer.logger.Warning.Log("Client tried to level up player level goal when not able to, likely desync, research manager will be resynced now.");
                if (MultiplayerCore.socketManager != null)
                {
                    MultiplayerCore.socketManager.SyncResearchTimer = 0.0f;
                    MultiplayerCore.socketManager.SendToAll(new SyncResearchManagerPacket(Shapez2Multiplayer.Research));
                }
            }
        }
    }
}
