using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using System;
using System.IO;
using System.Threading;

namespace Shapez2Multiplayer.Networking.Packets
{
    public class ChunkedPacket : IPacket
    {
        public Packet PacketTypeId => Packet.Chunked;
        public DeliveryMethod DeliveryMethod => DeliveryMethod.ReliableOrdered;
        public byte[] Data = null!;
        public uint Id;
        public bool cancel = false;
        public bool first = false;
        public bool finished = false;
        public uint Index;
        public uint TotalChunks;
        public const int ChunkSize = 1024 * 128;
        public const int ChunkThreshold = 1024 * 256;
        public const int MaxTotalDataSize = 1024 * 1024 * 100; // 100 MB

        public ChunkedPacket() { }

        public ChunkedPacket(uint id, bool first, byte[] data, bool finished, uint index, uint totalChunks)
        {
            Id = id;
            this.first = first;
            Data = data;
            this.finished = finished;
            Index = index;
            TotalChunks = totalChunks;
        }

        public ChunkedPacket(uint id, bool cancel)
        {
            Id = id;
            this.cancel = cancel;
        }

        public void Decode(Stream stream)
        {
            using BinaryReader reader = new BinaryReader(stream);
            Id = reader.ReadUInt32();
            cancel = reader.ReadBoolean();
            if (cancel) return;
            first = reader.ReadBoolean();
            Index = reader.ReadUInt32();
            TotalChunks = reader.ReadUInt32();
            var length = reader.ReadInt32();
            if (length > ChunkSize)
            {
                cancel = true;
                return;
            }
            Data = reader.ReadBytes(length);
            finished = reader.ReadBoolean();
        }

        public bool Encode(Stream stream)
        {
            using BinaryWriter writer = new BinaryWriter(stream);
            writer.Write(Id);
            writer.Write(cancel);
            if (cancel) return true;
            writer.Write(first);
            writer.Write(Index);
            writer.Write(TotalChunks);
            writer.Write(Data.Length);
            writer.Write(Data);
            writer.Write(finished);
            return true;
        }

        private static uint CurrentId = 0;

        private const int MaxSendRetries = 20;
        private const int SendRetryDelayMs = 50;

        public static void Send(byte[] data, IConnection sender, Packet packet)
        {
            var id = CurrentId++;
            uint index = 1;
            uint total = (uint)System.MathF.Ceiling((float)data.Length / ChunkSize);
            for (int i = 0; i < data.Length; i += ChunkSize)
            {
                int remaining = data.Length - i;
                int size = remaining > ChunkSize ? ChunkSize : remaining;
                byte[] chunkData = new byte[size];
                System.Array.Copy(data, i, chunkData, 0, size);

                var chunk = new ChunkedPacket(id, i == 0, chunkData, i + size >= data.Length, index, total);
                var encoded = PacketExtensions.Encode(chunk);
                if (encoded != null)
                {
                    bool sent = false;
                    for (int attempt = 0; attempt < MaxSendRetries; attempt++)
                    {
                        sent = sender.Send(encoded, Packet.Chunked, DeliveryMethod.ReliableOrdered);
                        if (sent) break;
                        // Send buffer full: flush the connection to force Steam to transmit
                        // buffered data immediately, then wait briefly before retrying.
                        Shapez2Multiplayer.logger.Warning.Log($"Chunked packet {id} chunk {index}/{total}: send buffer full, flushing (attempt {attempt + 1}/{MaxSendRetries})");
                        sender.Flush();
                        Thread.Sleep(SendRetryDelayMs);
                    }
                    if (!sent)
                    {
                        Shapez2Multiplayer.logger.Error.Log($"Chunked packet {id}: chunk {index}/{total} failed after {MaxSendRetries} retries. Sending cancel.");
                        var cancel = new ChunkedPacket(id, true);
                        var cancelEncoded = PacketExtensions.Encode(cancel);
                        if (cancelEncoded != null) sender.Send(cancelEncoded, Packet.Chunked, DeliveryMethod.ReliableOrdered);
                        return;
                    }
                }
                index++;
            }
        }
    }
}
