namespace ProcessMonitor.Core.Interfaces;

public interface ITimerService
{
    void Start(TimeSpan interval, Action callback);
    void Stop();
}