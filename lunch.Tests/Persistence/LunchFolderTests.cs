using lunch.Persistence;
using System.IO;
using System.Text;
using Xunit;

namespace lunch.Tests.Persistence
{
    public class LunchFolderTests
    {
        private static readonly Encoding English = CodePagesEncodingProvider.Instance.GetEncoding(1252)!;
        private static readonly Encoding Ukrainian = CodePagesEncodingProvider.Instance.GetEncoding(1251)!;

        [Fact]
        public void Name_that_Java_can_read_keeps_its_own_folder()
        {
            Assert.Equal(Path.Combine("Artem", "lunch"), LunchFolder.Choose("Artem", "shared", English));
            Assert.Equal(Path.Combine("Jörg", "lunch"), LunchFolder.Choose("Jörg", "shared", English));
            Assert.Equal(Path.Combine("Артём", "lunch"), LunchFolder.Choose("Артём", "shared", Ukrainian));
            Assert.Equal(Path.Combine("Артём", "lunch"), LunchFolder.Choose("Артём", "shared", null));
        }

        [Fact]
        public void Name_that_Java_cannot_read_gets_the_shared_folder() =>
            Assert.Equal(Path.Combine("shared", "lunch"), LunchFolder.Choose("Артём", "shared", English));
    }
}
