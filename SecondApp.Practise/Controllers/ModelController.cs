using Microsoft.AspNetCore.Mvc;
using SecondApp.Practise.Models;

namespace SecondApp.Practise.Controllers
{
    public class ModelController : Controller
    {
        private List<Model> models = new() { 
        new Model{Id=1,Name="Corolla",MarkaId=1},
        new Model{Id=2,Name="Elantra",MarkaId=2},
        new Model{Id=3,Name="Maseratti",MarkaId=3}
        };
        public IActionResult Index(int?  markaId)
        {
            if (markaId is null)
            {
            return View();

            }
            return View(models.Where(m => m.MarkaId == markaId).ToList());
        }
    }
}
