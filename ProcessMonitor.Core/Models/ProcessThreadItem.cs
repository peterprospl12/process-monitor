using ThreadState = ProcessMonitor.Core.Enums.ThreadState;

namespace ProcessMonitor.Core.Models;

public class ProcessThreadItem
{
    public int Id { get; set; }
    public ThreadState State { get; set; }
    public int CurrentPriority { get; set; }
}