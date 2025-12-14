using System.Collections.ObjectModel;

namespace ProcessMonitor.Core.Models;

public class TrackedProcessSession
{
    public int ProcessId { get; set; }
    public string ProcessName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }

    public ObservableCollection<MemorySample> MemoryHistory { get; } = new();
    public DateTime NextUpdateAt { get; set; }
    
    public TrackedProcessSession(int processId, string processName)
    {
        ProcessId = processId;
        ProcessName = processName;
        StartTime = DateTime.Now;
    }   
}       