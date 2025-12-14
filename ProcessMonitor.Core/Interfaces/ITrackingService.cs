using System.Collections.ObjectModel;
using ProcessMonitor.Core.Models;

namespace ProcessMonitor.Core.Interfaces;

public interface ITrackingService : IDisposable
{
    ObservableCollection<TrackedProcessSession> TrackedSessions { get; }

    void StartTracking(int processId, string processName, TimeSpan interval);

    void StopTracking(int processId);

    void StopAllTracking();
    bool IsTracking(int processId);
}