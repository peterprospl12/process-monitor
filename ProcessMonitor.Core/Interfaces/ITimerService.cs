namespace ProcessMonitor.Core.Interfaces;

public interface ITimerService : IDisposable
{
    bool IsRunning { get; }
    void Start(TimeSpan interval, Action callback);
    void Stop();
}