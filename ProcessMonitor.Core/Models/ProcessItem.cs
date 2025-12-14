using ProcessMonitor.Core.Enums;

namespace ProcessMonitor.Core.Models;

public class ProcessItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public long MemoryUsageBytes { get; set; }
    public ProcessPriority PriorityClass { get; set; }
}