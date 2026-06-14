using System.Globalization;

namespace MonCarnetDeVoyage.Converters;

public class NullToVisibilityConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        bool hasValue = value is double d ? d != 0 : value is not null && !string.IsNullOrEmpty(value.ToString());
        bool invert = parameter?.ToString() == "invert";
        return invert ? !hasValue : hasValue;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
