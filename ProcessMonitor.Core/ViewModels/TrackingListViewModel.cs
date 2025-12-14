using System.Collections.ObjectModel;
using System.Collections.Specialized;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProcessMonitor.Core.Interfaces;
using ProcessMonitor.Core.Models;

namespace ProcessMonitor.Core.ViewModels;

public partial class TrackingListViewModel : ObservableObject
{
    private readonly IDispatcherService _dispatcherService;
    private readonly ITrackingService _trackingService;
    private readonly ITimerService _uiTimer;

    public TrackingListViewModel(ITrackingService trackingService, IDispatcherService dispatcherService,
        ITimerService timerService)
    {
        _trackingService = trackingService;
        _dispatcherService = dispatcherService;
        _uiTimer = timerService;

        foreach (var session in _trackingService.TrackedSessions) AddViewModel(session);

        _trackingService.TrackedSessions.CollectionChanged += OnSessionsChanged;
        _uiTimer.Start(TimeSpan.FromSeconds(1), UpdateDurations);
    }

    public ObservableCollection<TrackingItemViewModel> TrackedItems { get; } = [];

    private void OnSessionsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        _dispatcherService.Invoke(() =>
        {
            if (e.NewItems != null)
                foreach (TrackedProcessSession session in e.NewItems)
                    AddViewModel(session);

            if (e.OldItems != null)
                foreach (TrackedProcessSession session in e.OldItems)
                {
                    var vm = TrackedItems.FirstOrDefault(x => x.ProcessId == session.ProcessId);
                    vm?.MarkAsFinished();
                }
        });
    }

    private void UpdateDurations()
    {
        _dispatcherService.Invoke(() =>
        {
            foreach (var item in TrackedItems)
                if (item.IsActive)
                    item.RefreshTime();
        });
    }

    private void AddViewModel(TrackedProcessSession session)
    {
        var vm = new TrackingItemViewModel(session);

        if (session.MemoryHistory.Count > 0) vm.UpdateData(session.MemoryHistory.Last());

        session.MemoryHistory.CollectionChanged += (s, e) =>
        {
            if (e.NewItems != null && e.NewItems.Count > 0)
            {
                var newSample = (MemorySample)e.NewItems[0]!;

                _dispatcherService.Invoke(() => vm.UpdateData(newSample));
            }
        };

        TrackedItems.Add(vm);
    }

    [RelayCommand]
    private void StopTracking(TrackingItemViewModel item)
    {
        _trackingService.StopTracking(item.ProcessId);
        item.MarkAsFinished();
    }

    [RelayCommand]
    private void RemoveCard(TrackingItemViewModel item)
    {
        TrackedItems.Remove(item);
    }
}