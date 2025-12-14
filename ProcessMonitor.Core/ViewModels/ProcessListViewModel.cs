using System.Collections.ObjectModel;
using System.Collections.Specialized;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProcessMonitor.Core.Configuration;
using ProcessMonitor.Core.Enums;
using ProcessMonitor.Core.Interfaces;
using ProcessMonitor.Core.Models;

namespace ProcessMonitor.Core.ViewModels;

public partial class ProcessListViewModel
    : ObservableObject, IDisposable
{
    private readonly IDialogService _dialogService;
    private readonly IDispatcherService _dispatcherService;
    private readonly IProcessProvider _processProvider;
    private readonly MonitoringSettings _settings;
    private bool _disposed;

    private readonly ITimerService _timerService;
    private readonly ITrackingService _trackingService;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(AutoRefreshButtonText))]
    private bool _isAutoRefreshActive = true;

    [ObservableProperty] private ObservableCollection<ProcessItemViewModel> _processes = [];
    [ObservableProperty] private string _searchText = string.Empty;

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(ChangePriorityCommand))]
    private ProcessPriority? _selectedPriority;

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(ChangePriorityCommand))]
    private ProcessItemViewModel? _selectedProcess;


    public ProcessListViewModel(
        IDialogService dialogService,
        IProcessProvider processProvider,
        ITimerService timerService,
        ITrackingService trackingService,
        IDispatcherService dispatcherService,
        MonitoringSettings settings)
    {
        _dialogService = dialogService;
        _processProvider = processProvider;
        _timerService = timerService;
        _trackingService = trackingService;
        _dispatcherService = dispatcherService;
        _settings = settings;

        _trackingService.TrackedSessions.CollectionChanged += OnTrackedSessionsChanged;

        RefreshListCommand.Execute(null);

        if (IsAutoRefreshActive) StartTimer();
    }

    public string AutoRefreshButtonText => IsAutoRefreshActive ? "Stop refreshing" : "Resume refreshing";

    public IReadOnlyList<ProcessPriority> AvailablePriorities { get; } =
    [
        ProcessPriority.Idle,
        ProcessPriority.BelowNormal,
        ProcessPriority.Normal,
        ProcessPriority.AboveNormal,
        ProcessPriority.High,
        ProcessPriority.RealTime
    ];

    partial void OnSelectedProcessChanged(ProcessItemViewModel? value)
    {
        SelectedPriority = value?.PriorityClass;
    }

    private void OnTrackedSessionsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        _dispatcherService.Invoke(() =>
        {
            if (e.OldItems != null)
                foreach (TrackedProcessSession session in e.OldItems)
                {
                    var process = Processes.FirstOrDefault(p => p.Id == session.ProcessId);
                    if (process != null)
                        process.IsTracked = false;
                }

            if (e.NewItems != null)
                foreach (TrackedProcessSession session in e.NewItems)
                {
                    var process = Processes.FirstOrDefault(p => p.Id == session.ProcessId);
                    if (process != null)
                        process.IsTracked = true;
                }
        });
    }

    [RelayCommand(CanExecute = nameof(CanChangePriority))]
    private async Task ChangePriorityAsync()
    {
        if (SelectedProcess == null || SelectedPriority == null) return;

        var success = await _processProvider.SetPriorityAsync(SelectedProcess.Id, SelectedPriority.Value);

        if (success)
        {
            SelectedProcess.PriorityClass = SelectedPriority.Value;
        }
        else
        {
            _dialogService.ShowError(
                "Failed to change priority. Access denied or process does not exist.",
                "Error");
            SelectedPriority = SelectedProcess.PriorityClass;
        }
    }

    private bool CanChangePriority()
    {
        return SelectedProcess != null && SelectedPriority != null;
    }


    partial void OnSearchTextChanged(string value)
    {
        RefreshListCommand.Execute(null);
    }

    [RelayCommand]
    private void ToggleTracking()
    {
        if (SelectedProcess == null) return;

        if (SelectedProcess.IsTracked)
        {
            _trackingService.StopTracking(SelectedProcess.Id);

            SelectedProcess.IsTracked = false;
        }
        else
        {
            _trackingService.StartTracking(SelectedProcess.Id, SelectedProcess.Name,
                TimeSpan.FromSeconds(_settings.TrackingIntervalSeconds));

            SelectedProcess.IsTracked = true;
        }
    }

    [RelayCommand]
    private void ToggleAutoRefresh()
    {
        IsAutoRefreshActive = !IsAutoRefreshActive;

        if (IsAutoRefreshActive)
            StartTimer();
        else
            _timerService.Stop();
    }

    private void StartTimer()
    {
        _timerService.Start(TimeSpan.FromSeconds(_settings.RefreshIntervalSeconds), () => RefreshListCommand.Execute(null));
    }

    [RelayCommand]
    public async Task RefreshListAsync(CancellationToken token)
    {
        try
        {
            var selectedId = SelectedProcess?.Id;
            var currentProcesses = await _processProvider.GetAllProcessesAsync(token);

            Processes.Clear();

            foreach (var process in currentProcesses)
            {
                if (!MatchesSearchFilter(process))
                    continue;

                var vm = new ProcessItemViewModel(process)
                {
                    IsTracked = _trackingService.IsTracking(process.Id)
                };

                Processes.Add(vm);
            }

            if (selectedId.HasValue) SelectedProcess = Processes.FirstOrDefault(p => p.Id == selectedId.Value);
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Failed to refresh processes: {ex.Message}", "Error");
        }
    }

    private bool MatchesSearchFilter(ProcessItem process)
    {
        return string.IsNullOrWhiteSpace(SearchText) ||
               process.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase);
    }

    [RelayCommand]
    private async Task KillProcessAsync()
    {
        if (SelectedProcess == null) return;

        var confirm =
            _dialogService.AskConfirmation($"Are you sure you want to kill {SelectedProcess.Name}?", "Confirm Kill");
        if (!confirm) return;

        var success = await _processProvider.TerminateProcessAsync(SelectedProcess.Id, CancellationToken.None);

        if (success)
        {
            Processes.Remove(SelectedProcess);
            SelectedProcess = null;
        }
        else
        {
            _dialogService.ShowError("Could not terminate process. Access denied?", "Error");
        }
    }

    public void Dispose()
    {
        if (_disposed) return;

        _trackingService.TrackedSessions.CollectionChanged -= OnTrackedSessionsChanged;
        _timerService.Dispose();
        _disposed = true;

        GC.SuppressFinalize(this);
    }
}