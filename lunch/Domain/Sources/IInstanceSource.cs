using lunch.Models.Data;
using lunch.Models.Modpacks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lunch.Models.Sources
{
    internal interface IInstanceSource <TPrerequisites> where TPrerequisites : IInstanceLoadPrerequisites
    {
        public Modpack Cook(TPrerequisites prerequisites);
    }
}
