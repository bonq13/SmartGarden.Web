namespace SmartGarden.Web.Models;

public class Plant
{
    public string Name { get; set; } = "";
    public double SoilMoisture { get; set; }
    public bool IsAlive { get; set; } = true;
    public bool NeedsWater { get; set; }
}