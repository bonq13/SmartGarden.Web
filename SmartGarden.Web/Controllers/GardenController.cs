using Microsoft.AspNetCore.Mvc;
using SmartGarden.Web.Models;

namespace SmartGarden.Web.Controllers;

public class GardenController : Controller
{
    private static List<Plant> _plants = new()
    {
        new Plant { Name = "Rose", SoilMoisture = 65.5, NeedsWater = false },
        new Plant { Name = "Tomato", SoilMoisture = 58.2, NeedsWater = true },
        new Plant { Name = "Oak", SoilMoisture = 72.1, NeedsWater = false }
    };

    public IActionResult Index()
    {
        return View(_plants);
    }
    
    [HttpPost]
    public IActionResult Simulate()
    {
        foreach (var plant in _plants)
        {
            // Parowanie
            plant.SoilMoisture -= 3.0 + Random.Shared.NextDouble() * 2;
        
            // Deszcz (30% szans)
            if (Random.Shared.NextDouble() < 0.3)
                plant.SoilMoisture += Random.Shared.NextDouble() * 8;

            plant.SoilMoisture = Math.Clamp(plant.SoilMoisture, 0, 100);
            plant.IsAlive = plant.SoilMoisture > 0;
            plant.NeedsWater = plant.SoilMoisture < 60;
        }

        return RedirectToAction("Index");
    }
}