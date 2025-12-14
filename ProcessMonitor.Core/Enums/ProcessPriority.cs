namespace ProcessMonitor.Core.Enums;

public enum ProcessPriority
{
    Idle = 4,           
    BelowNormal = 6,
    Normal = 8,
    AboveNormal = 10,
    High = 13,
    RealTime = 24,
    Unknown = 0        
}