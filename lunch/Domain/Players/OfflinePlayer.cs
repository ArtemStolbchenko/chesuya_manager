using System;
using System.Security.Cryptography;
using System.Text;

namespace lunch.Models.Players
{
    /// <summary>
    /// The player id that belongs to a username without an account. Servers with online-mode=false
    /// and other launchers use the same rule, so inventories stay with the player.
    /// </summary>
    internal static class OfflinePlayer
    {
        /// <summary>A different spelling, including upper and lower case, is a different player.</summary>
        public static Guid IdOf(string username)
        {
            var id = MD5.HashData(Encoding.UTF8.GetBytes("OfflinePlayer:" + username));

            // Marks it as an id made from a name with MD5.
            id[6] = (byte)((id[6] & 0x0F) | 0x30);
            id[8] = (byte)((id[8] & 0x3F) | 0x80);
            return new Guid(id, bigEndian: true);
        }
    }
}
