using lunch.Models.Data;
using System.Text.Json;

namespace lunch.Models.Modpacks
{
    internal class ModpackService : IModpackService
    {
        private readonly ModpackSourceService modpackSourceService = new();

        public Modpack Find<TPrerequisites>(TPrerequisites prerequisites) where TPrerequisites : IInstanceLoadPrerequisites
        {
            var instanceSource = modpackSourceService.GetInstanceSourceForPrerequisites(prerequisites);

            return instanceSource.Cook(prerequisites);
        }

    }
}
