using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.Sockets;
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
        private static readonly TimeSpan OnlineCheckTimeout = TimeSpan.FromSeconds(5);

        // Two unrelated names, so that one that is blocked or gone doesn't look like no internet.
        private static readonly string[] WellKnownNames = ["github.com", "www.microsoft.com"];

        private readonly HttpClient client;
        private readonly Func<Task<bool>> isOnline;

        /// <param name="handler">Replaces the real connection in tests.</param>
        /// <param name="isOnline">Replaces the check for internet in tests.</param>
        public Network(HttpMessageHandler? handler = null, Func<Task<bool>>? isOnline = null)
        {
            client = new HttpClient(handler ?? new SocketsHttpHandler { ConnectTimeout = ConnectTimeout });

            // Some servers refuse programs that don't say what they are.
            client.DefaultRequestHeaders.UserAgent.ParseAdd("lunch");
            this.isOnline = isOnline ?? IsOnlineAsync;
        }

        /// <summary>
        /// Starts downloading an address. Reading the stream can still fail, if the connection
        /// is lost on the way.
        /// </summary>
        /// <exception cref="NoInternetException">This PC has no internet.</exception>
        /// <exception cref="NetworkException">This address doesn't work.</exception>
        public async Task<Stream> OpenAsync(Uri url)
        {
            try
            {
                var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead)
                    .ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                    return await response.Content.ReadAsStreamAsync().ConfigureAwait(false);

                using (response)
                    throw new NetworkException(Describe(response));
            }
            catch (HttpRequestException e)
            {
                if (CouldBeOffline(e) && !await isOnline().ConfigureAwait(false))
                    throw new NoInternetException(e);

                throw new NetworkException($"The server can't be reached. {e.Message}", e);
            }
            catch (OperationCanceledException e)
            {
                // HttpClient reports its own time limits this way.
                if (!await isOnline().ConfigureAwait(false))
                    throw new NoInternetException(e);

                throw new NetworkException("The server didn't answer in time.", e);
            }
        }

        public void Dispose() => client.Dispose();

        private static string Describe(HttpResponseMessage response)
        {
            var status = $"{(int)response.StatusCode} {response.ReasonPhrase}".TrimEnd();

            return response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Gone
                ? $"The file is no longer there. The server answered \"{status}\"."
                : $"The server answered \"{status}\".";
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
