using SQLite;

namespace MonCarnetDeVoyage.Models;

public enum Mood
{
    Excellent,
    Bien,
    Moyen,
    Difficile
}

public class Etape
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int VoyageId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public string Description { get; set; } = string.Empty;
    public string PhotoPath { get; set; } = string.Empty;
    public string WeatherNote { get; set; } = string.Empty;
    public Mood Mood { get; set; } = Mood.Bien;

    [Ignore]
    public string MoodEmoji => Mood switch
    {
        Mood.Excellent => "😄",
        Mood.Bien => "🙂",
        Mood.Moyen => "😐",
        Mood.Difficile => "😓",
        _ => "🙂"
    };

    [Ignore]
    public string MoodLabel => Mood switch
    {
        Mood.Excellent => "Excellent",
        Mood.Bien => "Bien",
        Mood.Moyen => "Moyen",
        Mood.Difficile => "Difficile",
        _ => "Bien"
    };

    [Ignore]
    public string FormattedDate => Date.ToString("dd MMM", new System.Globalization.CultureInfo("fr-FR"));

    [Ignore]
    public string DescriptionExcerpt => Description?.Length > 80
        ? Description[..80] + "…"
        : Description ?? string.Empty;
}
