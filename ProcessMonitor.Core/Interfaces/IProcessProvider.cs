using ProcessMonitor.Core.Enums;
using ProcessMonitor.Core.Models;

namespace ProcessMonitor.Core.Interfaces;

public interface IProcessProvider
{
    Task<List<ProcessItem>> GetAllProcessesAsync(CancellationToken ct = default);
    
    Task<ProcessDetail> GetProcessDetailAsync(int processId, CancellationToken ct = default);

    Task<bool> TerminateProcessAsync(int processId, CancellationToken ct = default);
    
    Task<bool> SetPriorityAsync(int processId, ProcessPriority priority);
    
    Task<long> GetProcessMemoryUsageAsync(int processId, CancellationToken ct = default);
    
}