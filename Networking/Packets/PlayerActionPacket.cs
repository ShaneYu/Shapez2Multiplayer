using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class PlayerActionPacket : IPacket
    {
        public Packet PacketTypeId => Packet.PlayerAction;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.ReliableOrdered;
        public IPlayerAction PlayerAction { get; set; }

        public PlayerActionPacket() { }

        public PlayerActionPacket(IPlayerAction playerAction)
        {
            PlayerAction = playerAction;
        }

        public void Decode(Stream stream)
        {
            Encoding.serializationVisitor = new BinarySerializationVisitor(false, false, Savegame.CurrentVersion, stream, Shapez2Multiplayer.GameSessionOrchestrator.DataSerializers, Shapez2Multiplayer.logger);
            if (stream.Position >= stream.Length)
            {
                Shapez2Multiplayer.logger.Error.Log("Received empty player action packet");
                return;
            }
            PlayerAction = Encoding.DecodePlayerAction(stream);
        }

        public bool Encode(Stream stream)
        {
            Encoding.serializationVisitor = new BinarySerializationVisitor(true, false, Savegame.CurrentVersion, stream, Shapez2Multiplayer.GameSessionOrchestrator.DataSerializers, Shapez2Multiplayer.logger);
            Encoding.Encode(PlayerAction, stream);
            return true;
        }
    }
}
