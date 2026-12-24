namespace EODHDLibrary.Internal;

/// <summary>
/// 60-second sliding-window gate with FIFO waiters.
/// </summary>
internal sealed class RateLimitGate : IDisposable
{
    public RateLimitGate(int maxRequestsPerMinute, TimeProvider timeProvider)
    {
        _maxRequestsPerMinute = maxRequestsPerMinute;
        _timeProvider = timeProvider;
    }

    public async Task WaitAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        Waiter waiter;
        lock (_sync)
        {
            ThrowIfDisposed();
            waiter = new Waiter();
            _waiters.Enqueue(waiter);
            TryReleaseWaiters();
        }

        await using var registration = cancellationToken.Register(static state =>
        {
            var tuple = ((RateLimitGate Gate, Waiter Waiter))state!;
            tuple.Gate.CancelWaiter(tuple.Waiter);
        }, (this, waiter));

        try
        {
            await waiter.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            CancelWaiter(waiter);
            throw;
        }
    }

    public void Dispose()
    {
        List<Waiter> waiters;
        lock (_sync)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _timer?.Dispose();
            _timer = null;
            waiters = [.. _waiters];
            _waiters.Clear();
        }

        foreach (var waiter in waiters)
        {
            waiter.TrySetDisposed();
        }
    }

    #region private
    private static readonly TimeSpan Window = TimeSpan.FromSeconds(60);
    private readonly int _maxRequestsPerMinute;
    private readonly TimeProvider _timeProvider;
    private readonly object _sync = new();
    private readonly Queue<Waiter> _waiters = new();
    private readonly Queue<DateTimeOffset> _dispatches = new();
    private ITimer? _timer;
    private bool _disposed;

    private void TryReleaseWaiters()
    {
        if (_disposed)
        {
            return;
        }

        PruneDispatches();
        while (_waiters.Count > 0 && _dispatches.Count < _maxRequestsPerMinute)
        {
            var waiter = _waiters.Dequeue();
            if (waiter.IsCompleted)
            {
                continue;
            }

            _dispatches.Enqueue(_timeProvider.GetUtcNow());
            waiter.TrySetResult();
        }

        ScheduleTimer();
    }

    private void PruneDispatches()
    {
        var cutoff = _timeProvider.GetUtcNow() - Window;
        while (_dispatches.Count > 0 && _dispatches.Peek() <= cutoff)
        {
            _dispatches.Dequeue();
        }
    }

    private void ScheduleTimer()
    {
        _timer?.Dispose();
        _timer = null;
        if (_disposed || _waiters.Count == 0 || _dispatches.Count < _maxRequestsPerMinute)
        {
            return;
        }

        var due = _dispatches.Peek() + Window - _timeProvider.GetUtcNow();
        if (due < TimeSpan.Zero)
        {
            due = TimeSpan.Zero;
        }

        _timer = _timeProvider.CreateTimer(static state =>
        {
            ((RateLimitGate)state!).OnTimer();
        }, this, due, Timeout.InfiniteTimeSpan);
    }

    private void OnTimer()
    {
        lock (_sync)
        {
            TryReleaseWaiters();
        }
    }

    private void CancelWaiter(Waiter waiter)
    {
        lock (_sync)
        {
            if (waiter.TrySetCanceled())
            {
                RemoveWaiter(waiter);
                TryReleaseWaiters();
            }
        }
    }

    private void RemoveWaiter(Waiter waiter)
    {
        if (_waiters.Count == 0)
        {
            return;
        }

        var remaining = new Queue<Waiter>(_waiters.Count);
        while (_waiters.Count > 0)
        {
            var current = _waiters.Dequeue();
            if (!ReferenceEquals(current, waiter))
            {
                remaining.Enqueue(current);
            }
        }

        while (remaining.Count > 0)
        {
            _waiters.Enqueue(remaining.Dequeue());
        }
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }

    private sealed class Waiter
    {
        public Task Task => _tcs.Task;

        public bool IsCompleted => _tcs.Task.IsCompleted;

        public bool TrySetResult()
        {
            return _tcs.TrySetResult();
        }

        public bool TrySetCanceled()
        {
            return _tcs.TrySetCanceled();
        }

        public void TrySetDisposed()
        {
            _tcs.TrySetException(new ObjectDisposedException(nameof(EodhdClient)));
        }

        #region private
        private readonly TaskCompletionSource _tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);
        #endregion
    }
    #endregion
}
