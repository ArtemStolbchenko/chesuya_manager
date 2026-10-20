using lunch.Models;
using lunch.Models.Data;
using lunch.Models.Sources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace lunch.Models.Modpacks
{
    internal class ModpackSourceService : IModpackSourceService
    {
        private const string SourcesNamespace = "lunch.Models.Sources";
        private readonly List<Type> SourceTypes;

        public ModpackSourceService()
        {
            SourceTypes = Assembly.GetExecutingAssembly()
                .DefinedTypes
                .Where(t =>
                    t.Namespace == SourcesNamespace &&
                    t.IsClass &&
                    !t.IsAbstract)
                .Select(t => t.AsType())
                .ToList();
        }

        public IInstanceSource<TPrerequisites> GetInstanceSourceForPrerequisites<TPrerequisites>(TPrerequisites prerequisites)
            where TPrerequisites : IInstanceLoadPrerequisites
        {
            var prerequisitesType = prerequisites.GetType();
            var targetSourceName = prerequisitesType.Name.Split("Prerequisites").First();
            var sourceType = SourceTypes.Where(st => st.Name.Contains(targetSourceName)).FirstOrDefault();

            if (sourceType == null)
            {
                Console.WriteLine($"Could not find source for prerequisites {prerequisitesType.Name}. Checked Sources: {SourceTypes.Count}");
            }

            var source = Activator.CreateInstance(sourceType!);

            return (IInstanceSource<TPrerequisites>)source!;
        }
    }
}
