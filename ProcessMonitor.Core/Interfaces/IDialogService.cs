namespace ProcessMonitor.Core.Interfaces;

public interface IDialogService
{
    void OpenTrackingWindow();
    void ShowError(string message, string title);
    bool AskConfirmation(string message, string title);
}