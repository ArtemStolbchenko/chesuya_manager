using System;

namespace lunch.Persistence.Files
{
    internal interface IFileBackedItemDictionary<TItem> where TItem : ISerializable
    {
        TItem this[Guid guid] { get; set; }
    }
}