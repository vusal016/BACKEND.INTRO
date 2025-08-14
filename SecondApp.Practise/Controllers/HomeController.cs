using Microsoft.AspNetCore.Mvc;
using SecondApp.Practise.Models;
using System.Diagnostics;

namespace SecondApp.Practise.Controllers
{
    public class HomeController : Controller
    {
        private List<Marka> markas = new List<Marka>()
        {
            new Marka{Id=1,Name="Toyota",Year=1234},
            new Marka{Id=2,Name="Hundai",Year=1567},
            new Marka{Id=3,Name="Maserati",Year=2002},
        };

        public IActionResult Index()
        {
            return View(markas);
        }

     

    }
}
