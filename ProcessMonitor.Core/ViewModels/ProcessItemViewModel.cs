using CommunityToolkit.Mvvm.ComponentModel;
using ProcessMonitor.Core.Enums;
using ProcessMonitor.Core.Models;

namespace ProcessMonitor.Core.ViewModels;

public partial class ProcessItemViewModel : ObservableObject
{
    [ObservableProperty] private bool _isTracked;
    [ObservableProperty] private ProcessPriority _priorityClass;

    public ProcessItemViewModel(ProcessItem model)
    {
        Model = model;
        PriorityClass = model.PriorityClass;
    }

    public ProcessItem Model { get; }

    public int Id => Model.Id;
    public string Name => Model.Name;
    public long MemoryUsageBytes => Model.MemoryUsageBytes;
}
