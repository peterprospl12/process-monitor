using System.Diagnostics;
using ProcessMonitor.Core.Enums;
using ProcessMonitor.Core.Interfaces;
using ProcessMonitor.Core.Models;
using ProcessMonitor.Infrastructure.Mappers;

namespace ProcessMonitor.Infrastructure.Services;

public class WindowsProcessProvider : IProcessProvider
{
    public Task<List<ProcessItem>> GetAllProcessesAsync(CancellationToken ct = default)
    {
        return Task.Run(() =>
        {
            var result = new List<ProcessItem>();
            var systemProcesses = Process.GetProcesses();

            foreach (var process in systemProcesses)
            {
                if (ct.IsCancellationRequested) break;

                try
                {
                    var item = new ProcessItem
                    {
                        Id = process.Id,
                        Name = process.ProcessName,
                        MemoryUsageBytes = process.WorkingSet64
                    };

                    try
                    {
                        item.PriorityClass = process.PriorityClass.ToDomain();
                    }
                    catch
                    {
                        item.PriorityClass = ProcessPriority.Unknown;
                    }

                    result.Add(item);
                }
                catch
                {
                    // ignored
                }
                finally
                {
                    process.Dispose();
                }
            }

            return result;
        }, ct);
    }

    public Task<ProcessDetail?> GetProcessDetailAsync(int processId, CancellationToken ct = default)
    {
        return Task.Run<ProcessDetail?>(() =>
        {
            try
            {
                using var process = Process.GetProcessById(processId);

                var details = new ProcessDetail
                {
                    ProcessId = process.Id,
                    Name = process.ProcessName,
                    ThreadCount = process.Threads.Count
                };

                try
                {
                    details.FileName = process.MainModule?.FileName ?? "Access Denied";

                    foreach (ProcessModule module in process.Modules)
                    {
                        if (ct.IsCancellationRequested) break;
                        details.Modules.Add(module.ModuleName);
                    }
                }
                catch (UnauthorizedAccessException)
                {
                    details.FileName = "Access Denied";
                }
                catch (InvalidOperationException)
                {
                    // Process may have exited
                }

                try
                {
                    foreach (ProcessThread thread in process.Threads)
                    {
                        if (ct.IsCancellationRequested) break;
                        details.Threads.Add(new ProcessThreadItem
                        {
                            Id = thread.Id,
                            State = thread.ThreadState.ToDomain(),
                            CurrentPriority = thread.CurrentPriority
                        });
                    }
                }
                catch (InvalidOperationException)
                {
                    // Process may have exited
                }

                return details;
            }
            catch (ArgumentException)
            {
                // Process with given ID not found
                return null;
            }
            catch (InvalidOperationException)
            {
                // Process has exited
                return null;
            }
        }, ct);
    }

    public async Task<bool> TerminateProcessAsync(int processId, CancellationToken ct = default)
    {
        try
        {
            using var p = Process.GetProcessById(processId);
            p.Kill();

            await p.WaitForExitAsync(ct);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public Task<bool> SetPriorityAsync(int processId, ProcessPriority priority)
    {
        try
        {
            using var process = Process.GetProcessById(processId);
            process.PriorityClass = priority.ToSystem();

            return Task.FromResult(true);
        }
        catch
        {
            return Task.FromResult(false);
        }
    }

    public Task<long> GetProcessMemoryUsageAsync(int processId, CancellationToken ct = default)
    {
        return Task.Run(() =>
        {
            using var p = Process.GetProcessById(processId);
            p.Refresh();
            return p.WorkingSet64;
        }, ct);
    }
}