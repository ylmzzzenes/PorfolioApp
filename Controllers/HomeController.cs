using Microsoft.AspNetCore.Mvc;

namespace PortfolioApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
