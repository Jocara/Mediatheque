using System.Globalization;
using MonCarnetDeVoyage.Models;

namespace MonCarnetDeVoyage.Converters;

public class StatusToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is VoyageStatus status)
        {
            return status switch
            {
                VoyageStatus.Planifie => Color.FromArgb("#3498DB"),
                VoyageStatus.EnCours => Color.FromArgb("#F39C12"),
                VoyageStatus.Termine => Color.FromArgb("#2ECC71"),
                _ => Color.FromArgb("#3498DB")
            };
        }
        return Color.FromArgb("#3498DB");
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
