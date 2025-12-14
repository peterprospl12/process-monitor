using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using ProcessMonitor.Core.Interfaces;
using ProcessMonitor.Core.Models;

namespace ProcessMonitor.Infrastructure.Services;

public class MemoryTrackingService(IProcessProvider processProvider) : ITrackingService
{
    private readonly ConcurrentDictionary<int, CancellationTokenSource> _activeTrackers = new();
    private readonly object _sessionsLock = new();
    private bool _disposed;

    public ObservableCollection<TrackedProcessSession> TrackedSessions { get; } = [];

    public void StartTracking(int processId, string processName, TimeSpan interval)
    {
        var cts = new CancellationTokenSource();
        if (!_activeTrackers.TryAdd(processId, cts))
        {
            cts.Dispose();
            return;
        }

        var session = new TrackedProcessSession(processId, processName);

        lock (_sessionsLock)
        {
            TrackedSessions.Add(session);
        }

        _ = MonitorLoopAsync(session, interval, cts.Token);
    }

    public void StopTracking(int processId)
    {
        if (_activeTrackers.TryRemove(processId, out var cts))
        {
            cts.Cancel();
            cts.Dispose();
        }

        lock (_sessionsLock)
        {
            var session = TrackedSessions.FirstOrDefault(s => s.ProcessId == processId);
            if (session != null)
            {
                session.EndTime = DateTime.Now;
                TrackedSessions.Remove(session);
            }
        }
    }

    public void StopAllTracking()
    {
        foreach (var cts in _activeTrackers.Values)
        {
            cts.Cancel();
            cts.Dispose();
        }

        _activeTrackers.Clear();

        lock (_sessionsLock)
        {
            TrackedSessions.Clear();
        }
    }

    public bool IsTracking(int processId)
    {
        return TrackedSessions.Any(s => s.ProcessId == processId);
    }

    private async Task MonitorLoopAsync(TrackedProcessSession session, TimeSpan interval,
        CancellationToken ct)
    {
        try
        {
            while (!ct.IsCancellationRequested)
            {
                session.NextUpdateAt = DateTime.Now.Add(interval);

                await Task.Delay(interval, ct);

                if (ct.IsCancellationRequested) break;

                try
                {
                    var memory = await processProvider.GetProcessMemoryUsageAsync(session.ProcessId, ct);

                    var sample = new MemorySample(DateTime.Now, memory);
                    session.MemoryHistory.Add(sample);
                }
                catch (Exception)
                {
                    StopTracking(session.ProcessId);
                    break;
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Expected when tracking is stopped
        }
    }

    public void Dispose()
    {
        if (_disposed) return;

        StopAllTracking();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}