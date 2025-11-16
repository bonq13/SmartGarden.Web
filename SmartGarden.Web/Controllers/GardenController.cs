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
}