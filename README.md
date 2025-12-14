# Process Monitor

A Windows desktop application for monitoring and managing system processes, built with **WPF** using **Clean Architecture** and **MVVM** patterns.

## 📋 Features

### Process List
- **Real-time process monitoring** with configurable auto-refresh interval
- **Search and filter** processes by name
- **Sortable columns** (Name, PID, Memory, Priority)
- **Process priority management** - change priority of running processes
- **Kill process** functionality with confirmation dialog
- **Visual tracking indicators** showing which processes are being monitored

### Memory Tracking
- **Track memory usage** for selected processes over time
- **Independent tracking tasks** - each process runs on a separate async task
- **Memory history visualization** with peak memory tracking
- **Real-time duration counter** for active tracking sessions
- **Start/Stop tracking** at any time

### Architecture Highlights
- ✅ Clean Architecture (Core → Infrastructure → UI)
- ✅ MVVM with CommunityToolkit.Mvvm
- ✅ Dependency Injection (Microsoft.Extensions.DependencyInjection)
- ✅ Async/await throughout
- ✅ Proper resource disposal (IDisposable)
- ✅ Separation of domain models from ViewModels

## 🖼️ Screenshots

### Main Window - Process List

![Main Window](docs/screenshots/main-window.png)

### Process Details Panel

![Process Details](docs/screenshots/process-details.png)

### Memory Tracking Window

![Tracking Window](docs/screenshots/tracking-window.png)

### Process Priority Change

![Priority Change](docs/screenshots/priority-change.png)

## 🏗️ Project Structure

```
ProcessMonitor/
├── ProcessMonitor.Core/          # Domain layer (no external dependencies)
│   ├── Configuration/            # Application settings
│   ├── Enums/                    # Domain enumerations
│   ├── Interfaces/               # Service contracts
│   ├── Models/                   # Domain models (POCO)
│   └── ViewModels/               # MVVM ViewModels
│
├── ProcessMonitor.Infrastructure/ # Infrastructure layer
│   ├── Mappers/                  # Domain <-> System type mappers
│   └── Services/                 # Service implementations
│
└── ProcessMonitor.UI/            # Presentation layer (WPF)
    ├── Controls/                 # UserControls
    ├── Converters/               # Value converters
    ├── Services/                 # UI-specific services
    └── Views/                    # Windows
```

## 🔧 Requirements

- **.NET 10.0** (or compatible)
- **Windows 10/11** (WPF application)
- Visual Studio 2022 / Rider / VS Code

## 🚀 Getting Started

### Clone the repository

```bash
git clone https://github.com/peterprospl12/process-monitor.git
cd process-monitor
```

### Build and run

```bash
dotnet build
dotnet run --project ProcessMonitor.UI
```

Or open `ProcessMonitor.sln` in Visual Studio/Rider and press F5.

## ⚙️ Configuration

Default monitoring intervals can be configured in `MonitoringSettings`:

| Setting | Default | Description |
|---------|---------|-------------|
| `RefreshIntervalSeconds` | 5 | Auto-refresh interval for process list |
| `TrackingIntervalSeconds` | 1 | Memory sampling interval |
| `UiUpdateIntervalSeconds` | 1 | UI update frequency in tracking window |

## 📦 Dependencies

- **CommunityToolkit.Mvvm** - MVVM toolkit with source generators
- **Microsoft.Extensions.DependencyInjection** - Dependency injection container

## 🎯 Key Design Decisions

1. **Clean Architecture** - Core project has no external dependencies, Infrastructure implements interfaces, UI references both
2. **Pure Domain Models** - `ProcessItem` is a POCO, `ProcessItemViewModel` handles UI concerns
3. **Async Timer Pattern** - Memory tracking uses `Task.Delay` loop for non-blocking sampling
4. **Disposable Resources** - All services and ViewModels properly implement `IDisposable`
5. **Event Unsubscription** - Tracked handlers are stored and properly removed to prevent memory leaks
