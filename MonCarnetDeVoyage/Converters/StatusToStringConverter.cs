using System.Globalization;
using MonCarnetDeVoyage.Models;

namespace MonCarnetDeVoyage.Converters;

public class StatusToStringConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is VoyageStatus status)
        {
            return status switch
            {
                VoyageStatus.Planifie => "Planifié",
                VoyageStatus.EnCours => "En cours",
                VoyageStatus.Termine => "Terminé",
                _ => "Planifié"
            };
        }
        return "Planifié";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
