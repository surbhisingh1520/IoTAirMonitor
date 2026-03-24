
using System.Diagnostics;
using IoTAirMonitor.Models;
using IoTAirMonitor.Services;
using Microsoft.AspNetCore.Mvc;

namespace IoTAirMonitor.Controllers
{
    public class HomeController : Controller
    {
        private readonly AirQualityService _service = new AirQualityService();

        public IActionResult Index()
        {
            var reading = _service.GetReading();
            return View(reading);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
