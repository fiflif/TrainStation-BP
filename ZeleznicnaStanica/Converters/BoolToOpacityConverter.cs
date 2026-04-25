using System.Globalization;
using System.Windows.Data;

namespace ZeleznicnaStanica.Converters;

public class BoolToOpacityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool active = value is true;
        if (parameter is string s && s == "invert") active = !active;
        return active ? 1.0 : 0.2;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}