namespace MonCarnetDeVoyage.Models;

public class VoyageStats
{
    public int TotalDays { get; set; }
    public int TotalEtapes { get; set; }
    public int Countries { get; set; }
    public double EstimatedKm { get; set; }

    public string TotalDaysLabel => TotalDays == 1 ? "1 jour" : $"{TotalDays} jours";
    public string TotalEtapesLabel => TotalEtapes == 1 ? "1 étape" : $"{TotalEtapes} étapes";
    public string CountriesLabel => Countries == 1 ? "1 pays" : $"{Countries} pays";
    public string EstimatedKmLabel => $"{EstimatedKm:F0} km";
}
