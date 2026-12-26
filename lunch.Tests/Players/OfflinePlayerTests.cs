using lunch.Models.Players;
using Xunit;

namespace lunch.Tests.Players
{
    public class OfflinePlayerTests
    {
        [Theory]
        [InlineData("Notch", "b50ad385-829d-3141-a216-7e7d7539ba7f")]
        [InlineData("notch", "42653081-a90e-3475-b3d6-3550cdb43f8e")]
        public void Id_follows_the_rule_of_offline_servers(string username, string id) =>
            Assert.Equal(id, OfflinePlayer.IdOf(username).ToString());
    }
}
