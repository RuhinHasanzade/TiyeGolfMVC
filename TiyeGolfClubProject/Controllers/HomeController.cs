using Microsoft.AspNetCore.Mvc;

namespace TiyeGolfClubProject.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
