using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;
using Core.Localization;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class PauseHandler : PacketHandler<PausePacket>
    {
        public static HUDDialogSimpleInfo? Dialog;

        protected override void Handle(PausePacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            Shapez2Multiplayer.BypassSimulationSpeedCheck = true;
            Shapez2Multiplayer.SimulationSpeed.IsPaused = packet.Pause;
            Shapez2Multiplayer.BypassSimulationSpeedCheck = false;
            if (packet.Pause)
            {
                if (packet.PauseReason != null)
                {
                    if (Dialog == null)
                    {
                        Dialog = Shapez2Multiplayer.DialogStack.Show<HUDDialogSimpleInfo>(Globals.Resources.UIDialogSimpleInfoPrefab);
                        Dialog.GetComponentInChildren<HUDButton>(true).gameObject.SetActiveSelfExt(false);
                        Dialog.Init("mutliplayer.paused-dialog.title".T(), packet.PauseReason);
                    }
                    else
                    {
                        Dialog.Init("mutliplayer.paused-dialog.title".T(), packet.PauseReason);
                    }
                }
            }
            else
            {
                Dialog?.GetComponentInChildren<HUDButton>(true).gameObject.SetActiveSelfExt(true);
                Dialog?.Close();
                Dialog = null;
            }
        }
    }
}
