namespace ProcessMonitor.Core.Configuration;

public class MonitoringSettings
{
    public int RefreshIntervalSeconds { get; set; } = 5;

    public int TrackingIntervalSeconds { get; set; } = 1;

    public int UiUpdateIntervalSeconds { get; set; } = 1;
}
