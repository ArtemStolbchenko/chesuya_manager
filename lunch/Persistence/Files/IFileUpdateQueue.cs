using System;

namespace lunch.Persistence.Files
{
    internal interface IFileUpdateQueue
    {
        void Stage(ISerializable change);
    }
}