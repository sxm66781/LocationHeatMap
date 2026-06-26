using SQLite;

namespace LocationHeatMapApp.Models;

public class LocationRecord
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public DateTime CreatedAt { get; set; }
}