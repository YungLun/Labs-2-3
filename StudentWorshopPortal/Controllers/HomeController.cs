using Microsoft.AspNetCore.Mvc;
using StudentWorshopPortal.Models;
using System.Diagnostics;

namespace StudentWorshopPortal.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            ViewData["Title"] = "Student Workshop Portal";
            return View();
        }

        public IActionResult Maintenance()
        {
            ViewData["Title"] = "Maintenance";

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
