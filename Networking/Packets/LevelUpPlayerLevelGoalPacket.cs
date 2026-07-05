using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using Game.Core.Research;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class LevelUpPlayerLevelGoalPacket : IPacket
    {
        public Packet PacketTypeId => Packet.LevelUpPlayerLevelGoal;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.ReliableOrdered;
        public PlayerLevelGoalId PlayerLevelGoalId;

        public LevelUpPlayerLevelGoalPacket() { }

        public LevelUpPlayerLevelGoalPacket(PlayerLevelGoalId playerLevelGoalId)
        {
            PlayerLevelGoalId = playerLevelGoalId;
        }

        public void Decode(Stream stream)
        {
            using BinaryReader reader = new BinaryReader(stream);
            PlayerLevelGoalId = new PlayerLevelGoalId(reader.ReadString());
        }

        public bool Encode(Stream stream)
        {
            using BinaryWriter writer = new BinaryWriter(stream);
            writer.Write(PlayerLevelGoalId.Id);
            return true;
        }
    }
}
