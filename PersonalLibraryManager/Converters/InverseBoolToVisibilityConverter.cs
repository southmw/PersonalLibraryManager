using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace PersonalLibraryManager.Converters;

/// <summary>
/// bool 값을 반전하여 Visibility로 변환하는 컨버터
/// true -> Collapsed, false -> Visible
/// </summary>
public class InverseBoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
            return boolValue ? Visibility.Collapsed : Visibility.Visible;
        return Visibility.Visible;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Visibility visibility)
            return visibility != Visibility.Visible;
        return false;
    }
}
