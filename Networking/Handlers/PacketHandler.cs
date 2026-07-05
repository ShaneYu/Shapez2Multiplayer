using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public interface IPacketHandler
    {
        void Handle(IPacket packet, IConnection? connection, PlayerIdentity? routedFrom = null);
    }

    public abstract class PacketHandler<T> : IPacketHandler where T : IPacket
    {
        public void Handle(IPacket packet, IConnection? connection, PlayerIdentity? routedFrom = null)
        {
            if (packet is T typedPacket)
            {
                Handle(typedPacket, connection, routedFrom);
            }
        }

        protected abstract void Handle(T packet, IConnection? connection, PlayerIdentity? routedFrom);
    }
}
