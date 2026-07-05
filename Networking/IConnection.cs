using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;
using System;

namespace Shapez2Multiplayer.Networking
{
    public interface IConnection : IEquatable<IConnection>
    {
        public PlayerIdentity Identity { get; }
        public uint Id { get; }
        public uint UniversalId { get; }
        public int Ping { get; }
        public string Name { get; }

        public void Close();
        public bool Send(byte[] data, Packet type, DeliveryMethod deliveryMethod);
        /// <summary>Flush any buffered outgoing messages immediately. Returns false if not supported or failed.</summary>
        public bool Flush();
    }
}

