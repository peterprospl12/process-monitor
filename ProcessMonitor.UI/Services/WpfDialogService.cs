using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using ProcessMonitor.Core.Interfaces;
using ProcessMonitor.UI.Views;

namespace ProcessMonitor.UI.Services;

public class WpfDialogService(IServiceProvider serviceProvider) : IDialogService
{
    public void OpenTrackingWindow()
    {
        var window = serviceProvider.GetRequiredService<TrackingWindow>();
        window.Show();
    }

    public void ShowError(string message, string title)
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
    }

    public bool AskConfirmation(string message, string title)
    {
        var result = MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question);
        return result == MessageBoxResult.Yes;
    }
}