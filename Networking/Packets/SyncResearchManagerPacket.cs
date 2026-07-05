using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using Game.Core.Research;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class SyncResearchManagerPacket : IPacket
    {
        public Packet PacketTypeId => Packet.SyncResearchManager;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.ReliableOrdered;
        public ResearchManager.SerializedData ResearchManagerSerializedData = null!;

        public SyncResearchManagerPacket() { }

        public SyncResearchManagerPacket(ResearchManager.SerializedData researchManagerSerializedData)
        {
            ResearchManagerSerializedData = researchManagerSerializedData;
        }

        public SyncResearchManagerPacket(ResearchManager researchManager)
        {
            ResearchManagerSerializedData = Encoding.SerializeResearchManager(researchManager);
        }

        public void Decode(Stream stream)
        {
            ResearchManagerSerializedData = Encoding.DecodeResearchManagerSerializedData(stream);
        }

        public bool Encode(Stream stream)
        {
            Encoding.Encode(ResearchManagerSerializedData, stream);
            return true;
        }
    }
}
