using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using ProcessMonitor.Core.Interfaces;
using ProcessMonitor.Core.ViewModels;
using ProcessMonitor.Infrastructure.Services;
using ProcessMonitor.UI.Services;
using ProcessMonitor.UI.Views;

namespace ProcessMonitor.UI;

public partial class App : Application
{
    public App()
    {
        Services = ConfigureServices();
    }

    public new static App Current => (App)Application.Current;
    public IServiceProvider Services { get; }


    private static IServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        services.AddTransient<IProcessProvider, WindowsProcessProvider>();
        services.AddSingleton<ITrackingService, MemoryTrackingService>();

        services.AddSingleton<IDialogService, WpfDialogService>();
        services.AddTransient<ITimerService, WpfTimerService>();
        services.AddSingleton<IDispatcherService, WpfDispatcherService>();

        services.AddTransient<ProcessListViewModel>();
        services.AddTransient<ProcessDetailsViewModel>();
        services.AddTransient<TrackingListViewModel>();

        services.AddTransient<MainViewModel>();

        services.AddTransient<MainWindow>();
        services.AddTransient<TrackingWindow>();

        return services.BuildServiceProvider();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var mainWindow = Services.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }
}