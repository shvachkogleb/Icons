using Microsoft.AspNetCore.Mvc;

namespace Ikony.Controllers
{
    public class MainPageController : Controller
    {
        public IActionResult MainPage()
        {
            return View();
        }
    }
}
