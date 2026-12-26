using lunch.Languages;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace lunch.Models.Internet
{
    /// <summary>
    /// The only way to the internet. A test fails if code outside this namespace opens a
    /// connection.
    /// </summary>
    internal sealed class Network : IDisposable
    {
        private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(15);
        private static readonly TimeSpan GitSilenceLimit = TimeSpan.FromSeconds(30);
        private static readonly TimeSpan OnlineCheckTimeout = TimeSpan.FromSeconds(5);

        // Two unrelated names, so that one that is blocked or gone doesn't look like no internet.
        private static readonly string[] WellKnownNames = ["github.com", "www.microsoft.com"];

        private readonly HttpClient client;
        private readonly Func<Task<bool>> isOnline;
        private readonly TimeSpan gitSilenceLimit;
        private readonly TimeSpan[] textPauses;

        /// <param name="handler">Replaces the real connection in tests.</param>
        /// <param name="isOnline">Replaces the check for internet in tests.</param>
        /// <param name="gitSilenceLimit">How long a git server may send nothing, shorter in tests.</param>
        /// <param name="textPauses">How long to wait before each new try to read a text, shorter in tests.</param>
        public Network(
            HttpMessageHandler? handler = null,
            Func<Task<bool>>? isOnline = null,
            TimeSpan? gitSilenceLimit = null,
            TimeSpan[]? textPauses = null)
        {
            client = new HttpClient(handler ?? new SocketsHttpHandler { ConnectTimeout = ConnectTimeout });

            // Some servers refuse programs that don't say what they are.
            client.DefaultRequestHeaders.UserAgent.ParseAdd("lunch");
            this.isOnline = isOnline ?? IsOnlineAsync;
            this.gitSilenceLimit = gitSilenceLimit ?? GitSilenceLimit;
            this.textPauses = textPauses ?? [TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(3)];
        }

        /// <summary>
        /// Starts downloading an address. Reading the stream can still fail, if the connection
        /// is lost on the way.
        /// </summary>
        /// <param name="start">How many bytes to skip, to continue a download that was cut off.</param>
        /// <returns>
        /// The content, and whether it continues at <paramref name="start"/>. Not every server can
        /// do that. The others give the whole file.
        /// </returns>
        /// <exception cref="NoInternetException">This PC has no internet.</exception>
        /// <exception cref="NetworkException">This address doesn't work.</exception>
        public async Task<(Stream Content, bool Continues)> OpenAsync(
            Uri url, long start = 0, CancellationToken cancellation = default)
        {
            return await TranslateAsync(
                async () =>
                {
                    var response = await SendAsync(url, start, cancellation).ConfigureAwait(false);

                    if (start > 0 && IsWrongPart(response, start))
                    {
                        response.Dispose();
                        response = await SendAsync(url, 0, cancellation).ConfigureAwait(false);
                    }

                    if (response.IsSuccessStatusCode)
                    {
                        return (
                            await response.Content.ReadAsStreamAsync(cancellation).ConfigureAwait(false),
                            response.StatusCode == HttpStatusCode.PartialContent);
                    }

                    using (response)
                        throw new NetworkException(Describe(response), mayPass: MayPass(response.StatusCode));
                },
                cancellation).ConfigureAwait(false);
        }

        /// <summary>
        /// Gets a short text, such as the answer of a service. Tries a few times if the failure may
        /// pass.
        /// </summary>
        /// <param name="json">What to send along as a question. Null means only asking for the address.</param>
        /// <exception cref="NoInternetException">This PC has no internet.</exception>
        /// <exception cref="NetworkException">This address doesn't work.</exception>
        public async Task<string> ReadTextAsync(Uri url, string? json = null)
        {
            for (var attempt = 0; ; attempt++)
            {
                try
                {
                    return await TranslateAsync(() => AskAsync(url, json), default).ConfigureAwait(false);
                }
                catch (NetworkException e)
                    when (e is { MayPass: true } and not NoInternetException && attempt < textPauses.Length)
                {
                    await Task.Delay(textPauses[attempt]).ConfigureAwait(false);
                }
            }
        }

        /// <summary>
        /// Brings a copy of a git repo up to date, getting only what is new. Never asks for a
        /// login.
        /// </summary>
        /// <exception cref="NoInternetException">This PC has no internet.</exception>
        /// <exception cref="NetworkException">This repo can't be reached.</exception>
        /// <exception cref="GitCopyDamagedException">The copy has to be deleted first.</exception>
        public async Task FetchAsync(GitCopy copy, string address)
        {
            var lastSign = Environment.TickCount64;
            var givenUp = false;

            // Git has no time limits of its own, and a fetch that hangs can't be stopped from
            // outside. It is left behind, and stops by itself if the server comes back.
            var fetching = Task.Run(() => copy.Fetch(address, () =>
            {
                Volatile.Write(ref lastSign, Environment.TickCount64);
                return !Volatile.Read(ref givenUp);
            }));

            try
            {
                while (await Task.WhenAny(fetching, Task.Delay(gitSilenceLimit / 10)).ConfigureAwait(false) != fetching)
                {
                    if (Environment.TickCount64 - Volatile.Read(ref lastSign) < gitSilenceLimit.TotalMilliseconds)
                        continue;

                    Volatile.Write(ref givenUp, true);
                    throw new NetworkException(Texts.Now.ServerSilent);
                }

                await fetching.ConfigureAwait(false);
            }
            catch (NetworkException e) when (e is not NoInternetException)
            {
                if (!await isOnline().ConfigureAwait(false))
                    throw new NoInternetException(e);

                throw;
            }
        }

        public void Dispose() => client.Dispose();

        /// <summary>Turns everything that goes wrong into a <see cref="NetworkException"/>.</summary>
        private async Task<T> TranslateAsync<T>(Func<Task<T>> use, CancellationToken cancellation)
        {
            try
            {
                return await use().ConfigureAwait(false);
            }
            catch (HttpRequestException e)
            {
                if (CouldBeOffline(e) && !await isOnline().ConfigureAwait(false))
                    throw new NoInternetException(e);

                // The outer message of a failed secure connection only says to look inside. The one of a
                // server that can't be reached is better, because it names the server.
                var reason = e.InnerException is null or SocketException ? e.Message : e.GetBaseException().Message;
                throw new NetworkException(Texts.Now.ServerNotReached(reason), e);
            }
            catch (OperationCanceledException e) when (!cancellation.IsCancellationRequested)
            {
                // HttpClient reports its own time limits this way.
                if (!await isOnline().ConfigureAwait(false))
                    throw new NoInternetException(e);

                throw new NetworkException(Texts.Now.ServerSilent, e);
            }
        }

        private async Task<string> AskAsync(Uri url, string? json)
        {
            using var request = new HttpRequestMessage(json is null ? HttpMethod.Get : HttpMethod.Post, url);
            if (json is not null)
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            // Waits for the whole answer, so that the client's time limit covers all of it.
            using var response = await client.SendAsync(request).ConfigureAwait(false);

            return response.IsSuccessStatusCode
                ? await response.Content.ReadAsStringAsync().ConfigureAwait(false)
                : throw new NetworkException(Describe(response), mayPass: MayPass(response.StatusCode));
        }

        private async Task<HttpResponseMessage> SendAsync(Uri url, long start, CancellationToken cancellation)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            if (start > 0)
                request.Headers.Range = new RangeHeaderValue(start, null);

            return await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellation)
                .ConfigureAwait(false);
        }

        // Also when the server says that its file isn't longer than what is already there.
        private static bool IsWrongPart(HttpResponseMessage response, long start) =>
            response.StatusCode == HttpStatusCode.RequestedRangeNotSatisfiable
            || (response.StatusCode == HttpStatusCode.PartialContent
                && response.Content.Headers.ContentRange?.From != start);

        private static bool MayPass(HttpStatusCode status) =>
            status is HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests || (int)status >= 500;

        private static string Describe(HttpResponseMessage response)
        {
            var status = $"{(int)response.StatusCode} {response.ReasonPhrase}".TrimEnd();

            return response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Gone
                ? Texts.Now.FileGone(status)
                : Texts.Now.ServerAnswered(status);
        }

        // A server that refuses the connection was reached, so there is internet.
        private static bool CouldBeOffline(HttpRequestException e) =>
            e.HttpRequestError is HttpRequestError.NameResolutionError
            || (e.HttpRequestError is HttpRequestError.ConnectionError
                && e.InnerException is not SocketException { SocketErrorCode: SocketError.ConnectionRefused });

        /// <summary>Only looks names up, and doesn't contact the servers behind them.</summary>
        private static async Task<bool> IsOnlineAsync()
        {
            if (!NetworkInterface.GetIsNetworkAvailable())
                return false;

            var answers = await Task.WhenAll(WellKnownNames.Select(CanLookUpAsync)).ConfigureAwait(false);
            return answers.Contains(true);
        }

        private static async Task<bool> CanLookUpAsync(string name)
        {
            try
            {
                await Dns.GetHostAddressesAsync(name).WaitAsync(OnlineCheckTimeout).ConfigureAwait(false);
                return true;
            }
            catch (Exception e) when (e is SocketException or TimeoutException)
            {
                return false;
            }
        }
    }
}
