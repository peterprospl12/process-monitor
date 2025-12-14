namespace ProcessMonitor.Core.Models;

public class ProcessDetail
{
    public int ProcessId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public int ThreadCount { get; set; }

    public List<string> Modules { get; set; } = [];
    public List<ProcessThreadItem> Threads { get; set; } = [];
}