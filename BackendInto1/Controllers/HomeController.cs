using Microsoft.AspNetCore.Mvc;

namespace BackendInto1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index(int id)
        {
            return View();
        }
    }
}
