using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

using ISerializable = lunch.Persistence.ISerializable;

namespace lunch.Persistence.Files
{
    internal class FileBackedItemDictionary<TItem> : IFileBackedItemDictionary<TItem> where TItem : ISerializable
    {
        private static readonly ConcurrentDictionary<Guid, TItem> dictionary = [];
        private readonly IFileUpdateQueue fileStorageService;

        public FileBackedItemDictionary(IFileUpdateQueue fileStorageService)
        {
            this.fileStorageService = fileStorageService;
        }

        public TItem this[Guid guid]
        {
            get => Get(guid);
            set => Set(value);
        }

        private void Set(TItem item) => Set(item, new Guid(), DateTime.UtcNow);

        public Guid Set(TItem item, DateTime? timestamp = null) => Set(item, new Guid(), timestamp);

        public Guid Set(TItem item, Guid guid, DateTime? timestamp = null)
        {
            var dateTime = (timestamp ?? DateTime.UtcNow)!;

            dictionary[guid] = item;

            var state = new State(guid,
                                dateTime,
                                GetStateName(guid),
                                () => JsonSerializer.Serialize(item));

            fileStorageService.Stage(state);

            return guid;
        }

        public TItem Get(Guid guid)
        {
            if (dictionary.ContainsKey(guid))
            {
                return dictionary[guid];
            }

            throw new InvalidCastException();

        }

        private string GetStateName(Guid guid) => $"{typeof(TItem).Name}.{guid}";
    }
}
