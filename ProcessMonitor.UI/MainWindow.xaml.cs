using System.Windows;
using ProcessMonitor.Core.ViewModels;

namespace ProcessMonitor.UI;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}