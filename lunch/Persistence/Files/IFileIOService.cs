using System.Threading.Tasks;

namespace lunch.Persistence.Files
{
    internal interface IFileIOService
    {
        string? TryFind(string name);
        Task<bool> WriteAsync(ISerializable state);
    }
}