using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace LoreVcs.Unity.Editor.UI
{
    internal sealed class LoreStaleOperationGuard
    {
        private int version;

        public int Begin()
        {
            return Interlocked.Increment(ref version);
        }

        public void Invalidate()
        {
            Interlocked.Increment(ref version);
        }

        public bool IsCurrent(int operationVersion)
        {
            return Volatile.Read(ref version) == operationVersion;
        }
    }

    internal sealed class LoreRepositoryMutationQueue
    {
        private readonly ConcurrentDictionary<string, SemaphoreSlim> gates =
            new ConcurrentDictionary<string, SemaphoreSlim>(
                StringComparer.OrdinalIgnoreCase);

        public async Task RunAsync(string repositoryPath, Func<Task> operation)
        {
            var key = string.IsNullOrWhiteSpace(repositoryPath)
                ? "<global>"
                : Path.GetFullPath(repositoryPath);
            var gate = gates.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));
            await gate.WaitAsync();
            try
            {
                await operation();
            }
            finally
            {
                gate.Release();
            }
        }
    }
}
