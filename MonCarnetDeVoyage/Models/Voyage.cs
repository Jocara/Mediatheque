using SQLite;

namespace MonCarnetDeVoyage.Models;

public class Voyage
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(7);
    public string Description { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public VoyageStatus Status { get; set; } = VoyageStatus.Planifie;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public enum VoyageStatus
{
    Planifie,
    EnCours,
    Termine
}
