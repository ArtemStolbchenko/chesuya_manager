using System;
using System.IO;
using System.Security.Cryptography;

namespace lunch.Models.Downloading
{
    /// <summary>What there is so far of a file, and the hash of that. Starts with what is in the stream.</summary>
    internal sealed class PartialFile : IDisposable
    {
        private readonly IncrementalHash hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
        private readonly Stream stream;

        public PartialFile(Stream stream)
        {
            this.stream = stream;
            var buffer = new byte[81920];

            while (stream.Read(buffer) is > 0 and var count)
            {
                hash.AppendData(buffer, 0, count);
                Length += count;
            }
        }

        public long Length { get; private set; }

        public string Sha1 => Convert.ToHexStringLower(hash.GetCurrentHash());

        public void Append(ReadOnlySpan<byte> data)
        {
            stream.Write(data);
            hash.AppendData(data);
            Length += data.Length;
        }

        public void StartOver()
        {
            stream.SetLength(0);
            hash.GetHashAndReset();
            Length = 0;
        }

        public void Dispose() => hash.Dispose();
    }
}
