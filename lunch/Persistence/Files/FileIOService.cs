using Avalonia.Logging;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ISerializable = lunch.Persistence.ISerializable;

namespace lunch.Persistence.Files
{
    internal class FileIOService : IFileIOService
    {
        private const string FileExtension = "glek";

        public async Task<bool> WriteAsync(ISerializable state)
        {
            try
            {
                await File.WriteAllBytesAsync($"{state.Name}.{FileExtension}", Encoding.UTF8.GetBytes(state.Serialize()));
                return true;
            }
            catch (Exception exception)
            {
                Console.WriteLine($"[ERROR] Failed writing {state.Name}: {exception}");
                return false;
            }
        }

        public string? TryFind(string name)
        {
            try
            {
                return Encoding.UTF8.GetString(File.ReadAllBytes($"{name}.{FileExtension}"));
            }
            catch (Exception exception)
            {
                Console.WriteLine($"[ERROR] Failed Lookup {name}: {exception}");
                return null;
            }
        }
    }
}
