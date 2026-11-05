using Microsoft.AspNetCore.Mvc;
using RazorViewsProject.Models;

namespace RazorViewsProject.Controllers
{
    public class HomeController : Controller
    {
        [Route("/")]
        public IActionResult Index()
        {

            List<CityWeather> cityWeathers = new List<CityWeather>() {
                new CityWeather(){CityUniqueCode = "LDN", CityName = "London",DateAndTime = Convert.ToDateTime("2030-01-01 8:00"),
                                                   TemperatureFahrenheit = 33},
                new CityWeather(){ CityUniqueCode = "NYC", CityName = "NewYork", DateAndTime = Convert.ToDateTime("2030-01-01 3:00"),  
                                                    TemperatureFahrenheit = 60},
                new CityWeather(){CityUniqueCode = "PAR", CityName = "Paris", DateAndTime = Convert.ToDateTime("2030-01-01 9:00")
                                                ,TemperatureFahrenheit = 82 }
            };
            ViewData["CityWeather"] = cityWeathers;
            return View();
        }
    }
}
