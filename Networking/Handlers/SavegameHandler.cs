using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;
using Core.Localization;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Game.Core.Serialization;
using System;
using System.Collections.Generic;
using System.IO;
using static Shapez2Multiplayer.MultiplayerCore;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class SavegameHandler : PacketHandler<SavegamePacket>
    {
        protected override void Handle(SavegamePacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            if (MultiplayerCore.Hosting) return;
            Shapez2Multiplayer.logger.Info?.Log($"Attempting to load save due to SavegamePacket with Uid: {packet.Uid}");
            MultiplayerCore.ConnectingDialog?.OnClosed.Unregister(MultiplayerCore.DialogClosed);
            MultiplayerCore.ConnectingDialog?.Close();
            MultiplayerCore.ConnectingDialog = null;
            MultiplayerCore.connectionManager.StartSeperateThread();
            Sequence? sequence = Shapez2Multiplayer.MainMenuOrchestratorFadeOut(false);
            if (sequence == null) return;
            sequence.OnComplete(() =>
            {
                IReadOnlyDictionary<Type, IDataSerializer> dataSerializers = Shapez2Multiplayer.MainMenuOrchestratorBackgroundGameOrchestrator.DataSerializers;
                SavegameBlobReader savegameBlobReader = new SaveFileAccessor(Shapez2Multiplayer.MainMenuOrchestratorLogger).ReadFromStream(packet.SavegameEncoded, dataSerializers);
                Shapez2Multiplayer.MainMenuOrchestratorFlowNavigator.LoadSession(new GameStartOptionsContinueExisting(savegameBlobReader, false, packet.Uid, false)).ContinueWith(_ =>
                {
                    if (!MultiplayerCore.Client)
                    {
                        Shapez2Multiplayer.GameSessionOrchestrator.AudioManager.FadeOutMusic();
                        Shapez2Multiplayer.GameFlowNavigator.LoadMainMenu().ContinueWith(async _ =>
                        {
                            await UniTask.DelayFrame(1);
                            Shapez2Multiplayer.MainMenuOrchestratorDialogStack.Show<HUDDialogSimpleInfo>(Globals.Resources.UIDialogSimpleInfoPrefab).Init("multiplayer.disconnected-dialog.title".T(), GetReasonTranslation(DisconnectReason.Lostconnection));
                            Shapez2Multiplayer.MainMenuStateManagerUISoundPlayer.PlayError();
                        });
                        return;
                    }
                    MultiplayerCore.connectionManager.StopSeperateThread();
                    MultiplayerCore.connectionManager.HostDrawer = Shapez2Multiplayer.CreateOtherPlayerEntityPlacementDrawer();
                    MultiplayerCore.connectionManager.HostBuildingMassSelection = HUDMultiplayerMassSelectionsHost.Instance.CreateOtherPlayerHUDBuildingMassSelection(null);
                    MultiplayerCore.connectionManager.HostIslandMassSelection = HUDMultiplayerMassSelectionsHost.Instance.CreateOtherPlayerHUDIslandMassSelection(null);
                    Shapez2Multiplayer.GameSessionOrchestrator.LocalPlayer.HUDData.Pins.OnPinAdded.Register(MultiplayerEvents.OnPinAdded);
                    Shapez2Multiplayer.GameSessionOrchestrator.LocalPlayer.HUDData.Pins.OnPinRemoved.Register(MultiplayerEvents.OnPinRemoved);
                    ((IEntityPlacementStateController)Shapez2Multiplayer.EntityPlacementRunner).OnPlacementDataChanged.Register(MultiplayerEvents.OnPlacementDataChanged);
                    Shapez2Multiplayer.Research.PlayerLevelGoals.OnLeveledUp.Register(MultiplayerEvents.OnResearchPlayerLevelGoalManagerLeveledUpClient);
                    Shapez2Multiplayer.GameSessionOrchestrator.LocalPlayer.InteractionState.OnStateChanged.Register(MultiplayerEvents.OnPlayerInteractionStateChanged);
                    Shapez2Multiplayer.PlayerWaypoints.OnWaypointAdded.Register(MultiplayerEvents.OnWaypointAdded);
                    Shapez2Multiplayer.PlayerWaypoints.OnWaypointChanged.Register(MultiplayerEvents.OnWaypointChanged);
                    Shapez2Multiplayer.PlayerWaypoints.OnWaypointRemoved.Register(MultiplayerEvents.OnWaypointRemoved);
                    MultiplayerCore.connectionManager.FinishedConnecting = true;
                    foreach (var playerConn in MultiplayerCore.connectionManager.Connections)
                    {
                        if (playerConn.UniversalId != MultiplayerCore.connectionManager.UniversalId)
                        {
                            MultiplayerCore.connectionManager.PlayersDrawers.Add(playerConn.UniversalId, Shapez2Multiplayer.CreateOtherPlayerEntityPlacementDrawer());
                            MultiplayerCore.connectionManager.PlayersBuildingMassSelections.Add(playerConn.UniversalId, HUDMultiplayerMassSelectionsHost.Instance.CreateOtherPlayerHUDBuildingMassSelection(playerConn));
                            MultiplayerCore.connectionManager.PlayersIslandMassSelections.Add(playerConn.UniversalId, HUDMultiplayerMassSelectionsHost.Instance.CreateOtherPlayerHUDIslandMassSelection(playerConn));
                        }
                    }
                    MultiplayerCore.connectionManager.Send(new FinishedConnectingPacket());
                });
                Shapez2Multiplayer.MainMenuOrchestratorAnalyticsTracker.UIMenuContinueExistingGame();
            });
        }
    }
}
