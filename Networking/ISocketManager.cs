using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System;
using System.Collections.Generic;

namespace Shapez2Multiplayer.Networking
{
    public interface ISocketManager
    {
        IReadOnlyCollection<IConnection> Connected { get; }
        bool Valid { get; }
        event Action<IConnection> ConnectedEvent;
        event Action<IConnection> DisconnectedEvent;
        event Action<IConnection, byte[]> MessageEvent;
        void Close();
        void Update();
    }
}
