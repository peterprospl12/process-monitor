using System.Globalization;
using System.Windows.Data;
using ProcessMonitor.Core.Enums;

namespace ProcessMonitor.UI.Converters;

public class PriorityToStringConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is ProcessPriority priority)
            return priority switch
            {
                ProcessPriority.RealTime => "Real Time (!)",
                ProcessPriority.High => "High",
                ProcessPriority.AboveNormal => "Above Normal",
                ProcessPriority.Normal => "Normal",
                ProcessPriority.BelowNormal => "Below Normal",
                ProcessPriority.Idle => "Idle",
                ProcessPriority.Unknown => "Unknown",
                _ => "---"
            };
        return "---";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}