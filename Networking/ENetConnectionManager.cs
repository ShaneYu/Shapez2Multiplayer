using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using ENet;
using Shapez2Multiplayer.Networking.Packets;
using Steamworks;
using System;
using static Shapez2Multiplayer.MultiplayerCore;

namespace Shapez2Multiplayer.Networking
{
    public class ENetConnectionManager : IConnectionManager
    {
        public Host host;
        public Peer peer;
        public bool Connected = false;
        public IConnection Connection { get; }
        bool IConnectionManager.Connected => Connected;

        public event Action<DisconnectReason> DisconnectedEvent;
        public event Action ConnectedEvent;
        public event Action<byte[]> MessageEvent;

        public ENetConnectionManager(Host host, Peer peer)
        {
            this.host = host;
            this.peer = peer;
            Connection = new ENetConnection(peer, true);
        }

        public void Close()
        {
            peer.Disconnect(0);
            host.Flush();
            host.Dispose();
        }

        public void OnConnected()
        {
            Connected = true;
            if (SteamClient.IsValid) Connection.Send(PacketExtensions.Encode(new PlayerInfoPacket(SteamClient.Name))!, Packets.Packet.PlayerInfo, DeliveryMethod.ReliableOrdered);
            ConnectedEvent();
        }

        public void OnDisconnected(DisconnectReason reason)
        {
            Connected = false;
            DisconnectedEvent(reason);
        }

        public void OnMessage(ENet.Packet packet)
        {
            var buffer = new byte[packet.Length];
            packet.CopyTo(buffer);
            MessageEvent(buffer);
        }

        public void Update()
        {
            bool polled = false;

            while (!polled)
            {
                if (host.CheckEvents(out Event netEvent) <= 0)
                {
                    if (host.Service(0, out netEvent) <= 0)
                        break;

                    polled = true;
                }

                switch (netEvent.Type)
                {
                    case EventType.None:
                        break;

                    case EventType.Connect:
                        OnConnected();
                        break;

                    case EventType.Disconnect:
                        OnDisconnected(DisconnectReason.Lostconnection);
                        break;

                    case EventType.Timeout:
                        OnDisconnected(DisconnectReason.Timedout);
                        break;

                    case EventType.Receive:
                        OnMessage(netEvent.Packet);
                        netEvent.Packet.Dispose();
                        break;
                }
            }
        }
    }
}
