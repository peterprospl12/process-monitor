namespace ProcessMonitor.Core.Interfaces;

public interface IDispatcherService
{
    void Invoke(Action action);
    Task InvokeAsync(Func<Task> asyncAction);
}