using System.Windows.Threading;
using ProcessMonitor.Core.Interfaces;

namespace ProcessMonitor.UI.Services;

public class WpfTimerService : ITimerService
{
    private readonly DispatcherTimer _timer = new();
    private Action? _callback;

    public void Start(TimeSpan interval, Action callback)
    {
        _callback = callback;
        _timer.Interval = interval;
        _timer.Tick += (s, e) => _callback?.Invoke();
        _timer.Start();
    }

    public void Stop()
    {
        _timer.Stop();
    }
}