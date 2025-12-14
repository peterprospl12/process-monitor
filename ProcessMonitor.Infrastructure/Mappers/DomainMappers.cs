using System.Diagnostics;
using ProcessMonitor.Core.Enums;
using ThreadState = ProcessMonitor.Core.Enums.ThreadState;

namespace ProcessMonitor.Infrastructure.Mappers;

internal static class DomainMappers
{
    public static ProcessPriority ToDomain(this ProcessPriorityClass windowsPriority)
    {
        return windowsPriority switch
        {
            ProcessPriorityClass.Idle => ProcessPriority.Idle,
            ProcessPriorityClass.BelowNormal => ProcessPriority.BelowNormal,
            ProcessPriorityClass.Normal => ProcessPriority.Normal,
            ProcessPriorityClass.AboveNormal => ProcessPriority.AboveNormal,
            ProcessPriorityClass.High => ProcessPriority.High,
            ProcessPriorityClass.RealTime => ProcessPriority.RealTime,
            _ => ProcessPriority.Unknown
        };
    }

    public static ThreadState ToDomain(this System.Diagnostics.ThreadState state)
    {
        return state switch
        {
            System.Diagnostics.ThreadState.Initialized => ThreadState.Initialized,
            System.Diagnostics.ThreadState.Ready => ThreadState.Ready,
            System.Diagnostics.ThreadState.Running => ThreadState.Running,
            System.Diagnostics.ThreadState.Standby => ThreadState.Standby,
            System.Diagnostics.ThreadState.Terminated => ThreadState.Terminated,
            System.Diagnostics.ThreadState.Wait => ThreadState.Wait,
            System.Diagnostics.ThreadState.Transition => ThreadState.Transition,
            _ => ThreadState.Unknown
        };
    }

    public static ProcessPriorityClass ToSystem(this ProcessPriority domainPriority)
    {
        return domainPriority switch
        {
            ProcessPriority.Idle => ProcessPriorityClass.Idle,
            ProcessPriority.BelowNormal => ProcessPriorityClass.BelowNormal,
            ProcessPriority.Normal => ProcessPriorityClass.Normal,
            ProcessPriority.AboveNormal => ProcessPriorityClass.AboveNormal,
            ProcessPriority.High => ProcessPriorityClass.High,
            ProcessPriority.RealTime => ProcessPriorityClass.RealTime,
            _ => ProcessPriorityClass.Normal
        };
    }
}