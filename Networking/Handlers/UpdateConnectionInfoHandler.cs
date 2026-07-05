using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;
using System.Collections.Generic;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class UpdateConnectionInfoHandler : PacketHandler<UpdateConnectionInfoPacket>
    {
        protected override void Handle(UpdateConnectionInfoPacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            if (MultiplayerCore.Client)
            {
                foreach (var connectionInfo in packet.UpdateConnections)
                {
                    if (MultiplayerCore.connectionManager.ConnectionsDict.TryGetValue(connectionInfo.UniversalId, out PlayerIdentity c))
                    {
                        c.Update(connectionInfo);
                    }
                    else
                    {
                        MultiplayerCore.connectionManager.ConnectionsDict[connectionInfo.UniversalId] = connectionInfo;
                        MultiplayerCore.connectionManager.Connections.Add(connectionInfo);
                        MultiplayerCore.connectionManager.OnOtherPlayerConnected(connectionInfo);
                    }
                }
                foreach (var connectionId in packet.DeleteConnections)
                {
                    if (MultiplayerCore.connectionManager.ConnectionsDict.TryGetValue(connectionId, out PlayerIdentity connectionInfo))
                    {
                        MultiplayerCore.connectionManager.ConnectionsDict.Remove(connectionId);
                        MultiplayerCore.connectionManager.Connections.RemoveAll(c => c.UniversalId == connectionId);
                        MultiplayerCore.connectionManager.OnOtherPlayerDisconnected(connectionInfo);
                    }
                }
            }
        }
    }
}
