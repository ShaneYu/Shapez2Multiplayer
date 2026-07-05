using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System;
using static Shapez2Multiplayer.MultiplayerCore;

namespace Shapez2Multiplayer.Networking
{
    public interface IConnectionManager
    {
        IConnection Connection { get; }
        bool Connected { get; }
        event Action ConnectedEvent;
        event Action<DisconnectReason> DisconnectedEvent;
        event Action<byte[]> MessageEvent;
        void Close();
        void Update();
    }
}
