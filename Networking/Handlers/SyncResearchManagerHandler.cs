using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;
using Game.Core.Research;
using System;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class SyncResearchManagerHandler : PacketHandler<SyncResearchManagerPacket>
    {
        protected override void Handle(SyncResearchManagerPacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            if (connection != null)
            {
                Shapez2Multiplayer.logger.Warning.Log("Tried to handle SyncResearchManagerPacket on server");
                return;
            }
            var researchManager = Shapez2Multiplayer.Research;
            foreach (var id in packet.ResearchManagerSerializedData.ResearchProgress.UnlockedUpgradeIds)
            {
                var upgradeId = new Game.Core.Research.ResearchUpgradeId(id);
                if (!researchManager.Progress.IsManuallyUnlocked(upgradeId))
                {
                    var upgrade = researchManager.Layout.GetUpgrade(upgradeId);
                    researchManager.UnlockManager._OnPlayerAboutToUnlockResearch.Invoke(upgrade);
                    researchManager.UnlockManager.TryUnlock(upgrade, true);
                    researchManager.UnlockManager._OnResearchManuallyUnlockedByPlayer.Invoke(upgrade);
                }
            }
            var ShapeIdManager = researchManager.ShapeStorage.ShapeIdManager;
            foreach (var kvp in packet.ResearchManagerSerializedData.Shapes.StoredShapes)
            {
                var shapeId = ShapeIdManager.Resolve(kvp.Key);
                var current = researchManager.ShapeStorage.GetAmount(shapeId);
                if (current < kvp.Value)
                {
                    researchManager.ShapeStorage.Add(shapeId, (uint)(kvp.Value - current));
                }
                else if (current > kvp.Value)
                {
                    researchManager.ShapeStorage.TryTake(shapeId, (uint)(current - kvp.Value));
                }
            }
            researchManager.BlueprintCurrencyManager.SetBlueprintCurrency(packet.ResearchManagerSerializedData.BlueprintCurrency.BlueprintCurrency);
            researchManager.BlueprintCurrencyManager.TotalAmountSpent = packet.ResearchManagerSerializedData.BlueprintCurrency.TotalAmountSpent;
            if (researchManager.PointStorage.Points.Amount != packet.ResearchManagerSerializedData.PointCurrency.Points)
            {
                researchManager.PointStorage.Set(new ResearchPointCurrency(packet.ResearchManagerSerializedData.PointCurrency.Points));
            }
            researchManager.PointStorage.TotalSpent = new ResearchPointCurrency(packet.ResearchManagerSerializedData.PointCurrency.TotalSpent);
            foreach (var kvp in packet.ResearchManagerSerializedData.LinearUpgrades.UpgradeLevels)
            {
                var linearUpgradeId = new ResearchLinearUpgradeId(kvp.Key);
                if (!researchManager.LinearUpgradeManager.Levels.TryGetValue(linearUpgradeId, out int level) || level != kvp.Value)
                {
                    researchManager.LinearUpgradeManager.SetLevel(linearUpgradeId, kvp.Value);
                }
            }
            for (int i = researchManager.PlayerLevel.Level; i < packet.ResearchManagerSerializedData.PlayerLevel.Level; i++)
            {
                researchManager.PlayerLevel.GrantPlayerLevel();
            }
            var levels = researchManager.PlayerLevelGoals.Levels;
            var ResearchPlayerLevelGoalManagerOnLeveledUp = researchManager.PlayerLevelGoals._OnLeveledUp;
            var ResearchPlayerLevelGoalManagerOnChanged = researchManager.PlayerLevelGoals._OnChanged;
            foreach (var kvp in packet.ResearchManagerSerializedData.PlayerLevelGoals.GoalLevels)
            {
                var levelGoalId = new PlayerLevelGoalId(kvp.Key);
                var currentLevel = researchManager.PlayerLevelGoals.GetLevel(levelGoalId);
                if (currentLevel < kvp.Value)
                {
                    levels[levelGoalId] = kvp.Value;
                    ResearchPlayerLevelGoalManagerOnLeveledUp.Invoke(levelGoalId, kvp.Value);
                    ResearchPlayerLevelGoalManagerOnChanged.Invoke();
                    Shapez2Multiplayer.GameSessionOrchestratorDependencyContainer.Resolve<IUISoundPlayer>().PlayResearchUnlocked();
                }
                else if (currentLevel > kvp.Value)
                {
                    levels[levelGoalId] = kvp.Value;
                    ResearchPlayerLevelGoalManagerOnChanged.Invoke();
                }
            }
        }
    }
}
