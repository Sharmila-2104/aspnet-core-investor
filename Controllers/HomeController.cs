using Microsoft.AspNetCore.Mvc;
using MindReadersPrime.Models;
using System.Diagnostics;

namespace MindReadersPrime.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                return RedirectToAction("InvesList", "Investor");
            }
            else
            {
                HttpContext.Session.Clear();
            }
            return View();
        }
        [HttpPost]
        public IActionResult Index(String User, String Pass)
        {
            if (User == "Admin" && Pass == "Admin@123")
            {
                HttpContext.Session.SetInt32("MRSPC", 1);
                return RedirectToAction("InvesList", "Investor");
            }
            else
            {
            }
            return View();
        }

        public IActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public IActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}