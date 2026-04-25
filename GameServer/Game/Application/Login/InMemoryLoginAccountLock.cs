using System.Collections.Concurrent;
using System.Threading;

namespace GameServer.Game.Application.Login;

internal sealed class InMemoryLoginAccountLock : ILoginAccountLock
{
    private readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new(StringComparer.OrdinalIgnoreCase);

    public async Task<IAsyncDisposable> AcquireAsync(string account, CancellationToken cancellationToken)
    {
        var sem = _locks.GetOrAdd(account, _ => new SemaphoreSlim(1, 1));
        await sem.WaitAsync(cancellationToken);
        return new Releaser(sem);
    }

    private sealed class Releaser : IAsyncDisposable
    {
        private readonly SemaphoreSlim _sem;
        private bool _released;

        public Releaser(SemaphoreSlim sem)
        {
            _sem = sem;
        }

        public ValueTask DisposeAsync()
        {
            if (_released)
                return ValueTask.CompletedTask;
            _released = true;
            _sem.Release();
            return ValueTask.CompletedTask;
        }
    }
}
