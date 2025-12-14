namespace ProcessMonitor.Core.Models;

public readonly struct MemorySample(DateTime timestamp, long memoryUsageBytes)
{
    public DateTime Timestamp { get; } = timestamp;
    public long MemoryUsageBytes { get; } = memoryUsageBytes;
}