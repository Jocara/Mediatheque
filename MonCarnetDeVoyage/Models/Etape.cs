using SQLite;

namespace MonCarnetDeVoyage.Models;

public class Etape
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public int VoyageId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Today;
    public string Description { get; set; } = string.Empty;
    public string WeatherNote { get; set; } = string.Empty;
    public EtapeMood Mood { get; set; } = EtapeMood.Bien;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public enum EtapeMood
{
    Excellent,
    Bien,
    Moyen,
    Difficile
}
