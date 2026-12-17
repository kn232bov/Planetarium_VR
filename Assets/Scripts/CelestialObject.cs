using SQLite;

public class CelestialObject
{
    [PrimaryKey] public string Key { get; set; }
    public int SortOrder { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    public string Description { get; set; }
    public string Diameter { get; set; }
    public string Mass { get; set; }
    public string Distance { get; set; }
    public string OrbitalPeriod { get; set; }
    public string RotationPeriod { get; set; }
    public string Temperature { get; set; }
    public string DisplayMode { get; set; }   // "Hologram" or "Immersive"
    public float InitialScale { get; set; }   // відносний розмір голограми (1 = 1 м)
    public float AppearDuration { get; set; } // секунди анімації появи
}