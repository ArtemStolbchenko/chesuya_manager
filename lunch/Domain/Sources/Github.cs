using LibGit2Sharp;
using lunch.Models.Data;
using lunch.Models.Modpacks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lunch.Models.Sources
{
    internal class Github : IInstanceSource<GithubPrerequisites>
    {
        public Modpack Cook(GithubPrerequisites prerequisites)
        {
            Repository.Clone(
                prerequisites.RepoUrl,
                prerequisites.LocalTargetPath);
            
            return null;
        }
    }
}
