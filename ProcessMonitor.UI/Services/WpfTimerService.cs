using System.Windows.Threading;
using ProcessMonitor.Core.Interfaces;

namespace ProcessMonitor.UI.Services;

public class WpfTimerService : ITimerService
{
    private readonly DispatcherTimer _timer = new();
    private Action? _callback;
    private bool _disposed;

    public bool IsRunning => _timer.IsEnabled;

    public void Start(TimeSpan interval, Action callback)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        _callback = callback;
        _timer.Interval = interval;
        _timer.Tick += OnTimerTick;
        _timer.Start();
    }

    public void Stop()
    {
        _timer.Tick -= OnTimerTick;
        _timer.Stop();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        _callback?.Invoke();
    }

    public void Dispose()
    {
        if (_disposed) return;

        Stop();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}