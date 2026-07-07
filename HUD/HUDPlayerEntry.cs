using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Networking.Handlers;
using Shapez2Multiplayer.Utilities;
using Core.Dependency;
using Core.Localization;
using TMPro;
using Unity.Mathematics;
using UnityEngine.Events;
using Shapez2Multiplayer.Core.Models;
using System.Linq;
using Game.Core.Modding;

namespace Shapez2Multiplayer.UI
{
  public class HUDPlayerEntry : HUDComponent
  {
    public PlayerIdentity Identity { get; set; } = null!;
    public TextMeshProUGUI NameText { get; set; } = null!;
    public TextMeshProUGUI PingText { get; set; } = null!;
    public HUDButton KickButton { get; set; } = null!;
    public HUDButton GoToButton { get; set; } = null!;

    [Construct]
    private void Construct()
    {
      // Only host can kick other players
      KickButton.Interactable = MultiplayerCore.Hosting && Identity.UniversalId != 0;
      KickButton.Text = "multiplayer.kick".T();
      KickButton.OnClick.AddListener(new UnityAction(() =>
      {
        if (MultiplayerCore.socketManager != null)
        {
          var conn = MultiplayerCore.socketManager.Connected.FirstOrDefault(c => c.UniversalId == Identity.UniversalId);
          if (conn != null)
          {
            MultiplayerCore.socketManager.Disconnect(conn, MultiplayerCore.DisconnectReason.Kicked);
            conn.Close();
          }
        }
      }));

      // Go To button: disabled for the local player's own entry
      GoToButton.Text = "multiplayer.goto".T();
      GoToButton.OnClick.AddListener(new UnityAction(() => { GoToPlayer(); }));
    }

    /// <summary>
    /// Moves the local viewport camera to the target player's last known cursor position.
    /// Cursor positions are already tracked in HUDMultiplayerCursors — no extra network call needed.
    /// </summary>
    private void GoToPlayer()
    {
      if (Shapez2Multiplayer.GameSessionOrchestrator == null) return;

      float3 targetPosition = float3.zero;
      bool found = false;
      HUDCursor targetCursor = null;

      // 1. Identify and resolve the target player's cursor
      if (Identity.UniversalId == 0 && HUDMultiplayerCursors.Instance?.HostCursor != null)
      {
        targetCursor = HUDMultiplayerCursors.Instance.HostCursor;
        targetPosition = targetCursor.WorldPosition;
        found = true;
      }
      else if (HUDMultiplayerCursors.Instance != null &&
               HUDMultiplayerCursors.Instance.TryGetCursor(Identity, out targetCursor))
      {
        targetPosition = targetCursor.WorldPosition;
        found = true;
      }

      if (!found || targetCursor == null) return;
      if (Shapez2Multiplayer.HUD == null || Shapez2Multiplayer.HUD.Parts == null) return;

      var hudPartList = (System.Collections.Generic.List<HUDPart>)Shapez2Multiplayer.HUD.Parts;
      HUDWaypoints hudPart = hudPartList.OfType<HUDWaypoints>().FirstOrDefault();

      if (hudPart == null)
      {
        return;
      }

      var localViewport = HUDWaypointsHelper.ViewportField(hudPart);
      if (localViewport == null) return;

      PlayerWaypoint targetWaypoint = new PlayerWaypoint
      {
        Name = $"Teleport to {Identity.UniversalId}",
        UID = System.Guid.NewGuid().ToString("N"),
        PositionX = targetPosition.x,
        PositionY = targetPosition.z,

        // Layer fallbacks: Use target cursor settings, mirror local layout if null
        IslandLayer = targetCursor.ViewportIslandLayer ?? localViewport.IslandLayer,
        BuildingLayer = targetCursor.ViewportBuildingLayer ?? localViewport.BuildingLayer,

        // Retain local camera rotation and angle properties to prevent orientation snapping
        Zoom = localViewport.Zoom,
        Angle = localViewport.Angle,
        RotationDegrees = localViewport.RotationDegrees
      };

      if (HUDWaypointsHelper.InvokeJumpToWaypointInternal != null)
      {
        // This natively saves history, triggers HUD button updates, and calls RequestMoveToViewport
        HUDWaypointsHelper.InvokeJumpToWaypointInternal(hudPart, targetWaypoint, true);
      }
    }

    private void OnEnable()
    {
      InvokeRepeating(nameof(EntryUpdate), 0f, 1f);
    }

    private void OnDisable()
    {
      CancelInvoke();
    }

    public void EntryUpdate()
    {
      if (Identity.UniversalId == 0 &&
          MultiplayerCore.connectionManager != null &&
          MultiplayerCore.connectionManager.ConnectionManager != null &&
          MultiplayerCore.connectionManager.ConnectionManager.Connection != null)
      {
        var hostIdentity = MultiplayerCore.connectionManager.ConnectionManager.Connection.Identity;
        Identity.Ping = hostIdentity.Ping;
        Identity.Name = hostIdentity.Name;
      }

      NameText.text = Identity.Name ?? $"Player {Identity.UniversalId}";
      PingText.text = Identity.Ping.ToString();

      bool isLocalPlayer = MultiplayerCore.Client &&
                           MultiplayerCore.connectionManager != null &&
                           Identity.UniversalId == MultiplayerCore.connectionManager.UniversalId;
      GoToButton.Interactable = !isLocalPlayer;
    }

    public override void OnDispose()
    {
    }
  }
}
