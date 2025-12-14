using CommunityToolkit.Mvvm.ComponentModel;
using ProcessMonitor.Core.Interfaces;
using ProcessMonitor.Core.Models;

namespace ProcessMonitor.Core.ViewModels;

public partial class ProcessDetailsViewModel(IProcessProvider processProvider) : ObservableObject
{
    [ObservableProperty] private ProcessDetail? _details;

    [ObservableProperty] private bool _isLoading;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasSelectedProcess))]
    private ProcessItemViewModel? _selectedProcessItem;


    public bool HasSelectedProcess => SelectedProcessItem != null;

    public async Task LoadDetailsAsync(int processId, CancellationToken ct)
    {
        IsLoading = true;
        Details = null;

        try
        {
            Details = await processProvider.GetProcessDetailAsync(processId, ct);
        }
        catch
        {
            Details = null;
        }
        finally
        {
            IsLoading = false;
        }
    }
}