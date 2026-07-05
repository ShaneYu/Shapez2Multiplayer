using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using Game.Placement.Data;
using K4os.Hash.xxHash;
using System.IO;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class PlacementIndicatorDataPacket : IPacket
    {
        public Packet PacketTypeId => Packet.PlacementIndicatorData;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.Unreliable;
        public IPlacementData PlacementData;
        public PlacementInputHolder PlacementInputHolder;
        public ulong Hash;
        public bool Result;

        public static ulong LastHash = 0;
        public static bool SentToAllConnections = false;

        public PlacementIndicatorDataPacket() { }

        public PlacementIndicatorDataPacket(IPlacementData placementData, PlacementInputHolder placementInputHolder)
        {
            PlacementData = placementData;
            PlacementInputHolder = placementInputHolder;
        }

        public void Decode(Stream stream)
        {
            Encoding.serializationVisitor = new BinarySerializationVisitor(false, false, Savegame.CurrentVersion, stream, Shapez2Multiplayer.GameSessionOrchestrator.DataSerializers, Shapez2Multiplayer.logger);
            PlacementData = Encoding.DecodePlacementData(stream);
            PlacementInputHolder = Encoding.DecodePlacementInputHolder(stream);
        }

        public bool Encode(Stream stream)
        {
            Encoding.serializationVisitor = new BinarySerializationVisitor(true, false, Savegame.CurrentVersion, stream, Shapez2Multiplayer.GameSessionOrchestrator.DataSerializers, Shapez2Multiplayer.logger);
            Encoding.Encode(PlacementData, stream);
            Encoding.Encode(PlacementInputHolder, stream);
            if (stream is MemoryStream ms) Hash = XXH64.DigestOf(ms.ToArray());
            Result = Hash != LastHash || !SentToAllConnections;
            LastHash = Hash;
            return Result;
        }
    }
}
