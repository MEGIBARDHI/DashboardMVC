using Microsoft.AspNetCore.Mvc;

namespace DashboardMVC.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}