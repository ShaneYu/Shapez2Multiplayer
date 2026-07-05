using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class PinChangeHandler : PacketHandler<PinChangePacket>
    {
        protected override void Handle(PinChangePacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            Shapez2Multiplayer.IgnorePinEvents = true;
            if (packet.Remove)
            {
                if (!Shapez2Multiplayer.GameSessionOrchestrator.LocalPlayer.HUDData.Pins.TryUnpin(packet.Pin))
                {
                    Shapez2Multiplayer.logger.Warning.Log("Failed To Unpin, Likely Desync");
                }
            }
            else
            {
                if (!Shapez2Multiplayer.GameSessionOrchestrator.LocalPlayer.HUDData.Pins.TryPin(packet.Pin))
                {
                    Shapez2Multiplayer.logger.Warning.Log("Failed To Pin, Likely Desync");
                }
            }
            Shapez2Multiplayer.IgnorePinEvents = false;
        }
    }
}
