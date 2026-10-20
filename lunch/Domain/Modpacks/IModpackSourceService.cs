using lunch.Models.Data;
using lunch.Models.Sources;

namespace lunch.Models.Modpacks
{
    internal interface IModpackSourceService
    {
        IInstanceSource<TPrerequisites> GetInstanceSourceForPrerequisites<TPrerequisites>(TPrerequisites prerequisites) where TPrerequisites : IInstanceLoadPrerequisites;
    }
}