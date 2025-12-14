using CommunityToolkit.Mvvm.ComponentModel;
using ProcessMonitor.Core.Models;

namespace ProcessMonitor.Core.ViewModels;

public partial class TrackingItemViewModel : ObservableObject
{
    private readonly TrackedProcessSession _session;
    [ObservableProperty] private long _currentMemoryUsage;
    [ObservableProperty] private DateTime? _endTime;

    [ObservableProperty] private bool _isActive;
    [ObservableProperty] private string _memoryHistorySummary = string.Empty;
    [ObservableProperty] private long _peakMemoryUsage;

    public TrackingItemViewModel(TrackedProcessSession session)
    {
        _session = session;
        IsActive = true;
        if (session.MemoryHistory.Any()) UpdateData(session.MemoryHistory.Last());
    }

    public int ProcessId => _session.ProcessId;
    public string ProcessName => _session.ProcessName;
    public DateTime StartTime => _session.StartTime;

    public string DurationInfo
    {
        get
        {
            var end = IsActive ? DateTime.Now : EndTime ?? DateTime.Now;
            var span = end - StartTime;
            return $"Duration: {span:hh\\:mm\\:ss}";
        }
    }

    public void UpdateData(MemorySample sample)
    {
        CurrentMemoryUsage = sample.MemoryUsageBytes;

        if (CurrentMemoryUsage > PeakMemoryUsage)
            PeakMemoryUsage = CurrentMemoryUsage;

        var history = _session.MemoryHistory
            .TakeLast(5)
            .Select(x => $"{x.MemoryUsageBytes / 1024 / 1024} MB");

        MemoryHistorySummary = string.Join(" -> ", history);
    }

    public void MarkAsFinished()
    {
        if (!IsActive) return;

        IsActive = false;
        EndTime = DateTime.Now;
        RefreshTime();
    }

    public void RefreshTime()
    {
        OnPropertyChanged(nameof(DurationInfo));
    }
}