using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProcessMonitor.Core.Interfaces;

namespace ProcessMonitor.Core.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IDialogService _dialogService;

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