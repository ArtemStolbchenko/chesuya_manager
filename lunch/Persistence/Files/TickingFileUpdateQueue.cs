using Avalonia.Controls.Primitives;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace lunch.Persistence.Files
{
    internal class TickingFileUpdateQueue : IFileUpdateQueue
    {
        private const int AutosaveTimeMilliseconds = 10_000;
        private const int StartupDelayMilliseconds = 30_000;

        private readonly Timer queueFlushTimer;

        private static readonly SemaphoreSlim FileWriteLock = new(0, 1);

        private static readonly List<State> changesQueue = [];

        public readonly IFileIOService fileIOService;

        public TickingFileUpdateQueue(IFileIOService fileIOService)
        {
            this.fileIOService = fileIOService;

            queueFlushTimer = new Timer(Save, changesQueue, StartupDelayMilliseconds, AutosaveTimeMilliseconds);
        }

        public void Stage(State state)
        {
            changesQueue.Append(state);
        }
        

        private void Save(object? statesList) 
        {
            var states = (List<State>)statesList!;

            FileWriteLock.Wait();

            var saveTasks = states
                .GroupBy(s => s.Guid)
                .Select(g => g
                    .OrderByDescending(i => i.Timestamp)
                    .First())
                .Select(s => Task.Run(async () => await fileIOService.WriteAsync(s)));

            FileWriteLock.Release();

            // TODO: Force reset event


        }

        public void Stage(ISerializable change)
        {
            throw new NotImplementedException();
        }
    }
}
