using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Core.Models;
using Core.Localization;
using System.IO;
using System.Collections.Generic;

namespace Shapez2Multiplayer.Networking.Handlers
{
    public class ChunkedHandler : PacketHandler<ChunkedPacket>
    {
        public static readonly Dictionary<uint, Dictionary<uint, ChunkCacheData>> ChunkedPacketCache = new Dictionary<uint, Dictionary<uint, ChunkCacheData>>();
        public static readonly Dictionary<uint, ChunkCacheData> HostChunkedPacketCache = new Dictionary<uint, ChunkCacheData>();

        protected override void Handle(ChunkedPacket packet, IConnection? connection, PlayerIdentity? routedFrom)
        {
            var from = connection?.UniversalId;
            var cache = from == null ? HostChunkedPacketCache : ChunkedPacketCache.GetValueOrDefault(from.Value);
            if (from != null && cache == null)
            {
                cache = new Dictionary<uint, ChunkCacheData>();
                ChunkedPacketCache[from.Value] = cache;
            }

            if (packet.first)
            {
                cache[packet.Id] = new ChunkCacheData(packet.TotalChunks);
            }
            if (!cache.ContainsKey(packet.Id))
            {
                Shapez2Multiplayer.logger.Error.Log("Chunked packet received with id " + packet.Id + " but no cache entry was found.");
                return;
            }
            var cacheData = cache[packet.Id];
            if (packet.cancel)
            {
                cacheData.Stream.Dispose();
                cache.Remove(packet.Id);
                return;
            }
            if (packet.Index != cacheData.Index + 1)
            {
                Shapez2Multiplayer.logger.Error.Log("Chunked packet received out of order with id " + packet.Id + " but index " + packet.Index + " was received instead of " + (cacheData.Index + 1) + ". Discarding Entire Chunked Packet.");
                cacheData.Stream.Dispose();
                cache.Remove(packet.Id);
                return;
            }
            cacheData.Index = packet.Index;
            if (cacheData.Stream.Length + packet.Data.Length > ChunkedPacket.MaxTotalDataSize)
            {
                Shapez2Multiplayer.logger.Error.Log("Chunked packet with id " + packet.Id + " exceeded the max total data size. Discarding Entire Chunked Packet.");
                cacheData.Stream.Dispose();
                cache.Remove(packet.Id);
                return;
            }
            cacheData.Stream.Write(packet.Data);
            packet.Data = null!;

            if (MultiplayerCore.Client && !MultiplayerCore.connectionManager.FinishedConnecting && MultiplayerCore.ConnectingDialog != null)
            {
                MultiplayerCore.ConnectingDialog.Init("multiplayer.connecting-dialog.title".T(), new CombinedText("multiplayer.connecting-dialog.description".T(), new RawText("\n"), "multiplayer.connecting-dialog.recieving-data".T(), new RawText($" {cacheData.Index}/{cacheData.TotalChunks}")), "multiplayer.connecting-dialog.cancel".T());
            }

            if (!packet.finished) return;

            cacheData.Stream.Seek(0, SeekOrigin.Begin);
            var data = cacheData.Stream.ToArray();
            cacheData.Stream.Dispose();
            cache.Remove(packet.Id);
            MultiplayerCore.socketManager?.OnMessage(connection, data);
            MultiplayerCore.connectionManager?.OnMessage(data);
        }
    }

    public class ChunkCacheData
    {
        public MemoryStream Stream = new MemoryStream();
        public uint Index = 0;
        public uint TotalChunks;
        public ChunkCacheData(uint totalChunks)
        {
            TotalChunks = totalChunks;
        }
    }
}
