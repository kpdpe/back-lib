using System;
using System.Buffers.Binary;

namespace ScanPay.File.Model
{
    public static class PrintArtwork
    {
        public static (int Width, int Height) Validate(byte[] bytes)
        {
            // Bounded PNG-only upload; the provider performs final image decoding and print validation.
            byte[] signature = { 137, 80, 78, 71, 13, 10, 26, 10 };
            if (bytes == null || bytes.Length < 45 || bytes.Length > 3 * 1024 * 1024 ||
                !bytes.AsSpan(0, 8).SequenceEqual(signature) ||
                BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(8, 4)) != 13 ||
                !bytes.AsSpan(12, 4).SequenceEqual("IHDR"u8))
                throw new ArgumentException("Upload a PNG file no larger than 3 MiB.");
            int width = BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(16, 4));
            int height = BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(20, 4));
            if (width <= 0 || height <= 0 || (long)width * height > 100_000_000)
                throw new ArgumentException("Invalid or oversized artwork dimensions.");
            bool hasImage = false, hasEnd = false;
            for (int offset = 8; offset < bytes.Length;)
            {
                if (bytes.Length - offset < 12) throw new ArgumentException("Truncated PNG file.");
                uint length = BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(offset, 4));
                if (length > bytes.Length - offset - 12) throw new ArgumentException("Invalid PNG chunk.");
                var chunk = bytes.AsSpan(offset + 4, (int)length + 4);
                uint crc = uint.MaxValue;
                foreach (byte value in chunk)
                {
                    crc ^= value;
                    for (int bit = 0; bit < 8; bit++) crc = (crc >> 1) ^ ((crc & 1) == 1 ? 0xedb88320u : 0);
                }
                if (~crc != BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(offset + 8 + (int)length, 4)))
                    throw new ArgumentException("PNG checksum is invalid.");
                hasImage |= chunk[..4].SequenceEqual("IDAT"u8);
                offset += (int)length + 12;
                if (chunk[..4].SequenceEqual("IEND"u8))
                {
                    hasEnd = length == 0 && offset == bytes.Length;
                    break;
                }
            }
            if (!hasImage || !hasEnd) throw new ArgumentException("Incomplete PNG file.");
            return (width, height);
        }

    }
}
