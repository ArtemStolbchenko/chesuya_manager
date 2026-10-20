using System;

namespace lunch.Persistence
{
    internal interface ISerializable
    {
        string Name { get; }
        DateTime Timestamp { get; set; }

        string Serialize();
    }
}