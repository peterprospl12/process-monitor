using System.Windows;
using ProcessMonitor.Core.Interfaces;

namespace ProcessMonitor.UI.Services;

public class WpfDispatcherService : IDispatcherService
{
    public void Invoke(Action action)
    {
        if (Application.Current?.Dispatcher != null)
            Application.Current.Dispatcher.Invoke(action);
        else
            action();
    }

    public async Task InvokeAsync(Func<Task> asyncAction)
    {
        if (Application.Current?.Dispatcher != null)
            await Application.Current.Dispatcher.InvokeAsync(asyncAction).Task.Unwrap();
        else
            await asyncAction();
    }
}