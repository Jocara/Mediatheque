using MonCarnetDeVoyage.Models;
using System.Globalization;

namespace MonCarnetDeVoyage.Converters;

public class MoodToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is EtapeMood mood)
        {
            return mood switch
            {
                EtapeMood.Excellent => Color.FromArgb("#2ECC71"),
                EtapeMood.Bien      => Color.FromArgb("#3498DB"),
                EtapeMood.Moyen     => Color.FromArgb("#F39C12"),
                EtapeMood.Difficile => Color.FromArgb("#E74C3C"),
                _ => Color.FromArgb("#B3B3B3")
            };
        }
        return Color.FromArgb("#B3B3B3");
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
