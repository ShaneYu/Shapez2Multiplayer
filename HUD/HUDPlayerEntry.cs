using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Networking.Handlers;
using Shapez2Multiplayer.Utilities;
using Core.Dependency;
using Core.Localization;
using TMPro;
using UnityEngine.Events;
using Shapez2Multiplayer.Core.Models;
using System.Linq;

namespace Shapez2Multiplayer.UI
{
    public class HUDPlayerEntry : HUDComponent
    {
        public PlayerIdentity Identity { get; set; } = null!;
        public TextMeshProUGUI NameText { get; set; } = null!;
        public TextMeshProUGUI PingText { get; set; } = null!;
        public HUDButton KickButton { get; set; } = null!;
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
            NameText.text = Identity.Name ?? $"Player {Identity.UniversalId}";
            PingText.text = Identity.Ping.ToString();
        }

        public override void OnDispose()
        {
            
        }
    }
}
