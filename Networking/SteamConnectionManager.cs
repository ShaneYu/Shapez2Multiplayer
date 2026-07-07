using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using Steamworks;
using Steamworks.Data;
using System;
using System.Runtime.InteropServices;
using static Shapez2Multiplayer.MultiplayerCore;

namespace Shapez2Multiplayer.Networking
{
    public class SteamConnectionManager : ConnectionManager, IConnectionManager
    {
        public IConnection Connection { get; private set; }

        public bool Connected => base.Connected;

        public event Action<DisconnectReason> DisconnectedEvent;
        public event Action ConnectedEvent;
        public event Action<byte[]> MessageEvent;

        public SteamConnectionManager()
        {

        }

        public override void OnConnected(ConnectionInfo info)
        {
            base.OnConnected(info);
            Connection = new SteamConnection(base.Connection, true);
            new Friend(info.Identity.SteamId).RequestInfoAsync().ContinueWith(_ => SteamConnection.NameCache[base.Connection.Id] = new Friend(info.Identity.SteamId).Name);
            ConnectedEvent();
        }

        public override void OnDisconnected(ConnectionInfo info)
        {
            base.OnDisconnected(info);
            DisconnectedEvent(info.EndReason == NetConnectionEnd.Misc_Timeout || info.EndReason == NetConnectionEnd.Remote_Timeout ? DisconnectReason.Timedout : DisconnectReason.Lostconnection);
        }

        public override void OnMessage(IntPtr data, int size, long messageNum, long recvTime, int channel)
        {
            var buffer = new byte[size];
            Marshal.Copy(data, buffer, 0, size);
            MessageEvent(buffer);
        }

        public void Close()
        {
            base.Close();
        }

        public void Update()
        {
            SteamClient.RunCallbacks();
            Receive();
        }
    }
}
