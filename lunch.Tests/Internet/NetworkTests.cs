using lunch.Models.Internet;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.Internet
{
    public class NetworkTests
    {
        private static readonly Uri Address = new("https://test/a.jar");

        [Fact]
        public async Task Address_is_downloaded_as_it_is()
        {
            using var network = Network(
                () => new HttpResponseMessage { Content = new StringContent("abc") }, online: true);

            using var reader = new StreamReader((await network.OpenAsync(Address)).Content);

            Assert.Equal("abc", await reader.ReadToEndAsync());
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, "no longer there", false)]
        [InlineData(HttpStatusCode.Forbidden, "403", false)]
        [InlineData(HttpStatusCode.TooManyRequests, "429", true)]
        [InlineData(HttpStatusCode.ServiceUnavailable, "503", true)]
        public async Task Refusal_says_what_the_server_answered(HttpStatusCode status, string reason, bool mayPass)
        {
            using var network = Network(() => new HttpResponseMessage(status), online: false);

            var failure = await Assert.ThrowsAsync<NetworkException>(() => network.OpenAsync(Address));

            Assert.Contains(reason, failure.Message);
            Assert.Equal(mayPass, failure.MayPass);
        }

        [Theory]
        [InlineData(HttpRequestError.NameResolutionError, SocketError.HostNotFound)]
        [InlineData(HttpRequestError.ConnectionError, SocketError.NetworkUnreachable)]
        public async Task No_internet_is_told_apart_from_one_dead_server(HttpRequestError error, SocketError code)
        {
            Func<HttpResponseMessage> fail = () => throw new HttpRequestException(
                error, "Failed.", new SocketException((int)code));
            using var offline = Network(fail, online: false);
            using var online = Network(fail, online: true);

            await Assert.ThrowsAsync<NoInternetException>(() => offline.OpenAsync(Address));

            // The exact type, so this is not a NoInternetException.
            var failure = await Assert.ThrowsAsync<NetworkException>(() => online.OpenAsync(Address));
            Assert.Contains("can't be reached", failure.Message);
        }

        [Fact]
        public async Task Refused_connection_means_that_there_is_internet()
        {
            using var network = Network(
                () => throw new HttpRequestException(
                    HttpRequestError.ConnectionError,
                    "Refused.",
                    new SocketException((int)SocketError.ConnectionRefused)),
                online: false);

            await Assert.ThrowsAsync<NetworkException>(() => network.OpenAsync(Address));
        }

        [Theory]
        [InlineData(true, typeof(NetworkException))]
        [InlineData(false, typeof(NoInternetException))]
        public async Task Time_limit_of_the_connection_is_a_normal_failure(bool online, Type expected)
        {
            using var network = Network(() => throw new TaskCanceledException(), online);

            await Assert.ThrowsAsync(expected, () => network.OpenAsync(Address));
        }

        [Theory]
        [InlineData(HttpStatusCode.ServiceUnavailable, 3)]
        [InlineData(HttpStatusCode.NotFound, 1)]
        public async Task Text_is_asked_for_again_if_the_failure_may_pass(HttpStatusCode status, int expected)
        {
            var asked = 0;
            using var broken = Network(() => new HttpResponseMessage(asked++ < 5 ? status : HttpStatusCode.OK), online: true);

            await Assert.ThrowsAsync<NetworkException>(() => broken.ReadTextAsync(Address));
            Assert.Equal(expected, asked);

            asked = 0;
            using var recovers = Network(
                () => asked++ == 0
                    ? new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
                    : new HttpResponseMessage { Content = new StringContent("abc") },
                online: true);

            Assert.Equal("abc", await recovers.ReadTextAsync(Address, "{}"));
        }

        private static Network Network(Func<HttpResponseMessage> answer, bool online) =>
            new(new FakeServer(answer), () => Task.FromResult(online), textPauses: [TimeSpan.Zero, TimeSpan.Zero]);

        private sealed class FakeServer(Func<HttpResponseMessage> answer) : HttpMessageHandler
        {
            protected override async Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request, CancellationToken cancellationToken)
            {
                await Task.Yield();
                return answer();
            }
        }
    }
}
