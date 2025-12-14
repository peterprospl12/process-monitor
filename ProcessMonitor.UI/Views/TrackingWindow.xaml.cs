using System.Windows;
using ProcessMonitor.Core.ViewModels;

namespace ProcessMonitor.UI.Views;

public partial class TrackingWindow : Window
{
    public TrackingWindow(TrackingListViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}