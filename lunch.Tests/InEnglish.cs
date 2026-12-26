using lunch.Languages;
using System.Linq;
using System.Runtime.CompilerServices;

namespace lunch.Tests
{
    /// <summary>The tests expect English, whatever language lunch starts in for new players.</summary>
    internal static class InEnglish
    {
        public static Texts Texts { get; } = Language.All.Single(texts => texts.Code == "en");

        [ModuleInitializer]
        internal static void Use() => Language.Current.Texts = Texts;
    }
}
