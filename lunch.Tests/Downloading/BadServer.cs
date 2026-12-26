using lunch.Models.Blueprints;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace lunch.Tests.Downloading
{
    /// <summary>
    /// A real web server on this PC that can misbehave in ways that only happen on a real
    /// connection. Addresses that weren't set up get "not found".
    /// </summary>
    internal sealed class BadServer : IDisposable
    {
        private readonly TcpListener listener = new(IPAddress.Loopback, 0);
        private readonly CancellationTokenSource stop = new();

        public BadServer()
        {
            listener.Start();
            _ = AcceptAsync();
        }

        /// <summary>What to do for each address. Closing the connection comes by itself afterwards.</summary>
        public Dictionary<string, Func<Request, Task>> Answers { get; } = [];

        /// <summary>The address and the first byte asked for, in order.</summary>
        public ConcurrentQueue<(string Name, long Start)> Asked { get; } = [];

        public WebPlace At(string name) =>
            new(new Uri($"http://127.0.0.1:{((IPEndPoint)listener.LocalEndpoint).Port}/{name}"));

        public void Dispose()
        {
            stop.Cancel();
            listener.Dispose();
        }

        private async Task AcceptAsync()
        {
            try
            {
                while (true)
                    _ = AnswerAsync(await listener.AcceptTcpClientAsync(stop.Token));
            }
            catch (Exception e) when (e is OperationCanceledException or SocketException or ObjectDisposedException)
            {
                // The test is over.
            }
        }

        private async Task AnswerAsync(TcpClient client)
        {
            using (client)
            {
                try
                {
                    var stream = client.GetStream();
                    using var reader = new StreamReader(stream, Encoding.ASCII, leaveOpen: true);
                    var name = (await reader.ReadLineAsync(stop.Token))!.Split(' ')[1][1..];
                    long start = 0;

                    while (await reader.ReadLineAsync(stop.Token) is { Length: > 0 } header)
                    {
                        if (header.StartsWith("Range: bytes=", StringComparison.OrdinalIgnoreCase))
                            start = long.Parse(header["Range: bytes=".Length..].TrimEnd('-'));
                    }

                    Asked.Enqueue((name, start));
                    var request = new Request(stream, start, stop.Token);

                    if (Answers.TryGetValue(name, out var answer))
                        await answer(request);
                    else
                        await request.SendAsync("HTTP/1.1 404 Not Found", 0, default);
                }
                catch (Exception e) when (e is IOException or OperationCanceledException)
                {
                    // lunch gave up, or the test is over.
                }
            }
        }

        internal sealed record Request(Stream Stream, long Start, CancellationToken Stop)
        {
            /// <summary>Promises <paramref name="length"/> bytes, whatever the body really has.</summary>
            public async Task SendAsync(string status, long length, ReadOnlyMemory<byte> body, string headers = "")
            {
                await Stream.WriteAsync(
                    Encoding.ASCII.GetBytes($"{status}\r\nContent-Length: {length}\r\nConnection: close\r\n{headers}\r\n"),
                    Stop);
                await Stream.WriteAsync(body, Stop);
            }

            /// <summary>Gives the file from where it was asked for, but at most so many bytes.</summary>
            public Task ContinueAsync(byte[] file, int atMost = int.MaxValue)
            {
                var rest = file.AsMemory((int)Start);
                return SendAsync(
                    Start > 0 ? "HTTP/1.1 206 Partial Content" : "HTTP/1.1 200 OK",
                    rest.Length,
                    rest[..Math.Min(atMost, rest.Length)],
                    Start > 0 ? $"Content-Range: bytes {Start}-{file.Length - 1}/{file.Length}\r\n" : "");
            }

            public Task StayQuietAsync() => Task.Delay(Timeout.Infinite, Stop);
        }
    }
}
