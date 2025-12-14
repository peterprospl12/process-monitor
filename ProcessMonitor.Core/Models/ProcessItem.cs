using CommunityToolkit.Mvvm.ComponentModel;
using ProcessMonitor.Core.Enums;

namespace ProcessMonitor.Core.Models;

public partial class ProcessItem : ObservableObject
{
    [ObservableProperty] private bool _isTracked;
    [ObservableProperty] private ProcessPriority _priorityClass;

    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public long MemoryUsageBytes { get; set; }
}