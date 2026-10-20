using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lunch.Models.Data
{
    internal struct GithubPrerequisites : IInstanceLoadPrerequisites
    {
        public string LocalTargetPath { get; internal set; }
        public string RepoUrl { get; internal set; }
    }
}
