using System.Diagnostics;
using Ikony.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ikony.Controllers
{
    public class SaleIcons : Controller
    {
        private readonly ILogger<SaleIcons> _logger;

        public SaleIcons(ILogger<SaleIcons> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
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
