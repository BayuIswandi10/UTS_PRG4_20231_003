using Microsoft.AspNetCore.Mvc;

namespace UTS_PRG4_20231_003.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
