using System.Globalization;

namespace MauiAppPersonalInfo.Converters;

public class BoolToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isHealthy)
        {
            return isHealthy ? Color.FromArgb("#28A745") : Color.FromArgb("#DC3545");
        }
        return Color.FromArgb("#6C757D");
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
