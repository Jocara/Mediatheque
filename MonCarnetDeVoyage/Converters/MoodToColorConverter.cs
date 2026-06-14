using MonCarnetDeVoyage.Models;
using System.Globalization;

namespace MonCarnetDeVoyage.Converters;

public class MoodToColorConverter : IMultiValueConverter
{
    public object? Convert(object?[]? values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values is null || values.Length < 2) return Colors.Grey;
        if (values[0] is Mood selectedMood && values[1] is string moodStr &&
            Enum.TryParse<Mood>(moodStr, out var thisMood))
        {
            return selectedMood == thisMood ? Color.FromArgb("#4CAF50") : Color.FromArgb("#2A2A2A");
        }
        return Colors.Grey;
    }

    public object?[]? ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
