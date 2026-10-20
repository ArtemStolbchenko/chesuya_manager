using lunch.Models.Data;

namespace lunch.Models.Modpacks
{
    internal interface IModpackService
    {
        Modpack Find<TPrerequisites>(TPrerequisites prerequisites) where TPrerequisites : IInstanceLoadPrerequisites;
    }
}