using System.Diagnostics;
using MetricSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace MetricSystem.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(MetricsModel model)
        {
            if (ModelState.IsValid)
            {
                model.CalculateCelsius();
            }
            return View(model);
        }
    }
}
