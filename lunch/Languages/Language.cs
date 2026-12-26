using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;
using System.Linq;

namespace lunch.Languages
{
    /// <summary>The language that lunch speaks now. The window follows it when it changes.</summary>
    internal sealed partial class Language : ObservableObject
    {
        [ObservableProperty]
        private Texts texts = Usual;

        private Language()
        {
        }

        /// <summary>For players who never chose one.</summary>
        public static Texts Usual { get; } = new Transcarpathian();

        /// <summary>Every language, in the order in which the window lists them.</summary>
        public static IReadOnlyList<Texts> All { get; } =
        [
            Usual,
            new Ukrainian(),
            new Texts(),
            new German(),
            new Dutch(),
            new Norwegian(),
            new Polish(),
        ];

        public static Language Current { get; } = new();

        /// <summary>The usual language if there is none with this code, such as one from a newer lunch.</summary>
        public static Texts Find(string? code) => All.FirstOrDefault(texts => texts.Code == code) ?? Usual;
    }
}
