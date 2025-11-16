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
            plant.SoilMoisture -= 3.0 + Random.Shared.NextDouble() * 2;
            
            if (Random.Shared.NextDouble() < 0.3)
                plant.SoilMoisture += Random.Shared.NextDouble() * 8;

            plant.SoilMoisture = Math.Clamp(plant.SoilMoisture, 0, 100);
            plant.IsAlive = plant.SoilMoisture > 0;
            plant.NeedsWater = plant.SoilMoisture < 60;
        }

        return RedirectToAction("Index");
    }
    
    public IActionResult Report()
    {
        
        var report = new
        {
            Total = _plants.Count,
            Alive = _plants.Count(p => p.IsAlive),
            AvgMoisture = _plants.Average(p => p.SoilMoisture)
        };
        
        return View(report);
    }
    
    private static int _irrigatedToday = 0;

    [HttpPost]
    public IActionResult Water()
    {
        int count = 0;
        foreach (var plant in _plants)
        {
            if (plant.NeedsWater)
            {
                plant.SoilMoisture = Math.Min(100, plant.SoilMoisture + 15);
                plant.NeedsWater = plant.SoilMoisture < 60;
                count++;
            }
        }
        _irrigatedToday += count;
        TempData["Message"] = $"Watered {count} plants!";
        return RedirectToAction("Index");
    }
    
    
}