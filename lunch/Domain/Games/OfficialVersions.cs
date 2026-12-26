using lunch.Models.Blueprints;
using lunch.Models.Internet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lunch.Models.Games
{
    /// <summary>
    /// Looks up the official address and hash of an exact version, to lock it in a new blueprint.
    /// Installing never uses this.
    /// </summary>
    /// <param name="loaders">One for each kind of loader that lunch can install.</param>
    internal sealed class OfficialVersions(Network network, IEnumerable<ILoaderInstaller> loaders)
    {
        private static readonly Uri MinecraftList =
            new("https://piston-meta.mojang.com/mc/game/version_manifest_v2.json");

        /// <exception cref="GameFilesException">There is no such version, or Mojang's list can't be used.</exception>
        /// <exception cref="NetworkException">Mojang can't be asked.</exception>
        public async Task<LockedVersion> FindMinecraftAsync(string version)
        {
            var list = await network.ReadTextAsync(MinecraftList).ConfigureAwait(false);
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(list));

            return MojangFiles.Read(stream, "Mojang's list of versions", root =>
            {
                var found = root.RequiredList("versions").FirstOrDefault(v => v.RequiredText("id") == version)
                    ?? throw new GameFilesException(
                        $"Mojang doesn't know a Minecraft {version}. Correct the version and try again.");

                return new LockedVersion(
                    version,
                    new LockedFile(found.RequiredSha1("sha1"), [new WebPlace(found.RequiredUrl("url"))]));
            });
        }

        /// <exception cref="GameFilesException">There is no such version, or lunch can't install it.</exception>
        /// <exception cref="NetworkException">The loader's server can't be asked.</exception>
        public async Task<LoaderVersion> FindLoaderAsync(string type, string version, string minecraftVersion)
        {
            var loader = loaders.FirstOrDefault(l => l.Type == type)
                ?? throw new GameFilesException(
                    $"This version of lunch can't install the loader \"{type}\". Get a newer lunch and try again.");

            if (loader.WhyRefused(minecraftVersion) is { } reason)
                throw new GameFilesException(reason);

            var address = loader.InstallerAddress(minecraftVersion, version);
            string sha1;

            try
            {
                // These servers have a small file with the hash next to every file.
                sha1 = (await network.ReadTextAsync(new Uri(address.AbsoluteUri + ".sha1")).ConfigureAwait(false)).Trim();
            }
            catch (NetworkException e) when (!e.MayPass)
            {
                throw new GameFilesException(
                    $"The installer of {type} {version} for Minecraft {minecraftVersion} can't be found. Check the "
                        + $"version and try again. Its address would be {address}. Reason: {e.Message}",
                    e);
            }

            return sha1.Length == 40 && sha1.All(char.IsAsciiHexDigit)
                ? new LoaderVersion(
                    type, version, new LockedFile(sha1.ToLowerInvariant(), [new WebPlace(address)]))
                : throw new GameFilesException(
                    $"The server of {type} didn't give a usable hash for version {version}. Try again later.");
        }
    }
}
