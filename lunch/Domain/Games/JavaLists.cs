using lunch.Models.Blueprints;
using System;
using System.Collections.Generic;

namespace lunch.Models.Games
{
    /// <summary>
    /// The exact Java for each kind that Mojang's version files ask for. Those files only give a
    /// name without a hash, and Mojang changes what is behind that name. Keeping the hashes here
    /// means that nothing unchecked is used, and that everyone with this lunch gets the same Java.
    /// </summary>
    internal static class JavaLists
    {
        /// <summary>For 64-bit Windows.</summary>
        public static IReadOnlyDictionary<string, LockedFile> ByComponent { get; } =
            new Dictionary<string, LockedFile>
            {
                // Minecraft 1.19 to 1.20.4: Java 17.0.21.1
                ["java-runtime-gamma"] = List("5d9c7ff216ad4caeb0da99fb306bc0195d594b6a"),

                // Minecraft 1.20.5 to 1.21.11: Java 21.0.13.1
                ["java-runtime-delta"] = List("24da0f69072f1c2a97918923d89e78ff75e0d6d6"),

                // Minecraft 26.1 and newer: Java 25.0.5.1
                ["java-runtime-epsilon"] = List("d441e0e6d05f3cb87d3c522fa257734ea3c4260c"),
            };

        private static LockedFile List(string sha1) =>
            new(sha1, [new WebPlace(new Uri($"https://piston-meta.mojang.com/v1/packages/{sha1}/manifest.json"))]);
    }
}
