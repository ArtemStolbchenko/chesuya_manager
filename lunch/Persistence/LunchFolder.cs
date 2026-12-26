using System.IO;
using System.Text;

namespace lunch.Persistence
{
    /// <summary>Decides which folder holds everything that lunch keeps on this PC.</summary>
    internal static class LunchFolder
    {
        private const string Name = "lunch";

        /// <summary>
        /// The letters that programs such as Java can use in paths on this PC. Null if they can use all of them,
        /// as they can outside Windows.
        /// </summary>
        public static Encoding? CodePage => System.OperatingSystem.IsWindows()
            ? CodePagesEncodingProvider.Instance.GetEncoding(0)
            : null;

        /// <summary>
        /// Java is in this folder too, and can't start from a path with letters outside the PC's code page, such as
        /// a user folder "Артём" on an English Windows. The shared folder has the same plain name on every PC.
        /// </summary>
        /// <param name="ownData">Windows' folder for the data of programs, for this user only.</param>
        /// <param name="sharedData">The one for all users of the PC.</param>
        public static string Choose(string ownData, string sharedData, Encoding? codePage) =>
            Path.Combine(
                codePage is null || codePage.GetString(codePage.GetBytes(ownData)) == ownData ? ownData : sharedData,
                Name);
    }
}
