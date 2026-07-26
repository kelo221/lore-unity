using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace LoreVcs.Unity.Editor.UI
{
    internal sealed class LoreOperationSession : IDisposable
    {
        private readonly CancellationTokenSource cancellation =
            new CancellationTokenSource();

        public long Id { get; }
        public LoreOperationKind Kind { get; }
        public string RepositoryPath { get; }
        public string Name { get; }
        public CancellationToken CancellationToken => cancellation.Token;
        internal bool OwnsExecutionGate { get; set; }

        public LoreOperationSession(
            long id,
            LoreOperationKind kind,
            string repositoryPath,
            string name)
        {
            Id = id;
            Kind = kind;
            RepositoryPath = repositoryPath ?? string.Empty;
            Name = name ?? string.Empty;
        }

        public void Cancel()
        {
            cancellation.Cancel();
        }

        public void Dispose()
        {
            cancellation.Dispose();
        }
    }

    internal sealed class LoreOperationSessionManager
    {
        private readonly object sync = new object();
        private readonly SemaphoreSlim executionGate = new SemaphoreSlim(1, 1);
        private LoreOperationSession activeSession;
        private LoreOperationSession pendingRead;
        private LoreOperationSession pendingMutation;
        private bool mutationPending;
        private long nextId;

        public bool HasMutation
        {
            get
            {
                lock (sync)
                {
                    return mutationPending ||
                        activeSession?.Kind == LoreOperationKind.Mutation;
                }
            }
        }

        public long ActiveSessionId
        {
            get
            {
                lock (sync)
                    return activeSession?.Id ?? 0;
            }
        }

        public async Task<LoreOperationSession> BeginReadAsync(
            string repositoryPath,
            string name)
        {
            LoreOperationSession session;
            lock (sync)
            {
                if (mutationPending ||
                    activeSession?.Kind == LoreOperationKind.Mutation)
                {
                    return null;
                }

                activeSession?.Cancel();
                pendingRead?.Cancel();
                session = CreateSession(
                    LoreOperationKind.Read,
                    repositoryPath,
                    name);
                pendingRead = session;
            }

            return await AcquireAsync(session, false);
        }

        public async Task<LoreOperationSession> BeginMutationAsync(
            string repositoryPath,
            string name)
        {
            LoreOperationSession session;
            lock (sync)
            {
                if (mutationPending ||
                    activeSession?.Kind == LoreOperationKind.Mutation)
                {
                    return null;
                }

                mutationPending = true;
                activeSession?.Cancel();
                pendingRead?.Cancel();
                session = CreateSession(
                    LoreOperationKind.Mutation,
                    repositoryPath,
                    name);
                pendingMutation = session;
            }

            return await AcquireAsync(session, true);
        }

        public bool IsActive(LoreOperationSession session)
        {
            if (session == null)
                return false;
            lock (sync)
            {
                return ReferenceEquals(activeSession, session) &&
                    !session.CancellationToken.IsCancellationRequested;
            }
        }

        public bool IsActive(long sessionId)
        {
            lock (sync)
            {
                return activeSession != null &&
                    activeSession.Id == sessionId &&
                    !activeSession.CancellationToken.IsCancellationRequested;
            }
        }

        public void Complete(LoreOperationSession session)
        {
            if (session == null)
                return;

            var release = false;
            lock (sync)
            {
                if (ReferenceEquals(activeSession, session))
                    activeSession = null;
                if (ReferenceEquals(pendingRead, session))
                    pendingRead = null;
                if (ReferenceEquals(pendingMutation, session))
                    pendingMutation = null;
                if (session.Kind == LoreOperationKind.Mutation)
                    mutationPending = false;
                release = session.OwnsExecutionGate;
                session.OwnsExecutionGate = false;
            }

            if (release)
                executionGate.Release();
            session.Dispose();
        }

        public void CancelAll()
        {
            lock (sync)
            {
                activeSession?.Cancel();
                pendingRead?.Cancel();
                pendingMutation?.Cancel();
            }
        }

        private LoreOperationSession CreateSession(
            LoreOperationKind kind,
            string repositoryPath,
            string name)
        {
            return new LoreOperationSession(
                Interlocked.Increment(ref nextId),
                kind,
                repositoryPath,
                name);
        }

        private async Task<LoreOperationSession> AcquireAsync(
            LoreOperationSession session,
            bool mutation)
        {
            try
            {
                await executionGate.WaitAsync(session.CancellationToken);
            }
            catch (OperationCanceledException)
            {
                lock (sync)
                {
                    if (ReferenceEquals(pendingRead, session))
                        pendingRead = null;
                    if (mutation)
                    {
                        mutationPending = false;
                        if (ReferenceEquals(pendingMutation, session))
                            pendingMutation = null;
                    }
                }
                session.Dispose();
                return null;
            }

            lock (sync)
            {
                if (session.CancellationToken.IsCancellationRequested)
                {
                    if (ReferenceEquals(pendingRead, session))
                        pendingRead = null;
                    if (mutation)
                    {
                        mutationPending = false;
                        if (ReferenceEquals(pendingMutation, session))
                            pendingMutation = null;
                    }
                    executionGate.Release();
                    session.Dispose();
                    return null;
                }

                session.OwnsExecutionGate = true;
                activeSession = session;
                if (ReferenceEquals(pendingRead, session))
                    pendingRead = null;
                if (mutation)
                {
                    mutationPending = false;
                    if (ReferenceEquals(pendingMutation, session))
                        pendingMutation = null;
                }
                return session;
            }
        }
    }

    internal sealed class LoreRepositoryMutationQueue
    {
        private readonly ConcurrentDictionary<string, SemaphoreSlim> gates =
            new ConcurrentDictionary<string, SemaphoreSlim>(
                StringComparer.OrdinalIgnoreCase);

        public Task RunAsync(string repositoryPath, Func<Task> operation)
        {
            var key = string.IsNullOrWhiteSpace(repositoryPath)
                ? "<global>"
                : Path.GetFullPath(repositoryPath);
            return RunByKeyAsync(key, operation);
        }

        public Task RunNamedAsync(string mutationKey, Func<Task> operation)
        {
            var key = string.IsNullOrWhiteSpace(mutationKey)
                ? "<global>"
                : "<named:" + mutationKey.Trim() + ">";
            return RunByKeyAsync(key, operation);
        }

        private async Task RunByKeyAsync(string key, Func<Task> operation)
        {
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
