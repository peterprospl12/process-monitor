using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProcessMonitor.Core.Interfaces;
using ProcessMonitor.Core.Models;

namespace ProcessMonitor.Core.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IDialogService _dialogService;

    [ObservableProperty] private ObservableCollection<ProcessItem> _processes = [];
    [ObservableProperty] private ProcessItem? _selectedProcess;

    public MainViewModel(
        IDialogService dialogService,
        ProcessListViewModel listViewModel,
        ProcessDetailsViewModel detailsViewModel)
    {
        _dialogService = dialogService;
        ListViewModel = listViewModel;
        DetailsViewModel = detailsViewModel;

        ListViewModel.PropertyChanged += async (s, e) =>
        {
            if (e.PropertyName == nameof(ProcessListViewModel.SelectedProcess))
            {
                var selected = ListViewModel.SelectedProcess;

                DetailsViewModel.SelectedProcessItem = selected;

                if (selected != null) await DetailsViewModel.LoadDetailsAsync(selected.Id, CancellationToken.None);
            }
        };
    }

    public ProcessListViewModel ListViewModel { get; }
    public ProcessDetailsViewModel DetailsViewModel { get; }

    [RelayCommand]
    private void OpenTrackingWindow()
    {
        _dialogService.OpenTrackingWindow();
    }
}