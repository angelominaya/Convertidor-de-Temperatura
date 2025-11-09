using Microsoft.AspNetCore.Mvc;
using ConvertidorTemperatura.Models;

namespace ConvertidorTemperatura.Controllers
{
    public class TemperatureController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Transform(double celsius)
        {
            double fahrenheit = (celsius * 9 / 5) + 32;

            var modelo = new Temperature
            {
                Celsius = celsius,
                Fahrenheit = fahrenheit
            };

            return View("Result", modelo);
        }
    }
}
