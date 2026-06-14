using MonCarnetDeVoyage.Models;
using System.Globalization;

namespace MonCarnetDeVoyage.Converters;

public class MoodToEmojiConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is EtapeMood mood)
        {
            return mood switch
            {
                EtapeMood.Excellent => "😄",
                EtapeMood.Bien      => "🙂",
                EtapeMood.Moyen     => "😐",
                EtapeMood.Difficile => "😓",
                _ => "🙂"
            };
        }
        return "🙂";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
