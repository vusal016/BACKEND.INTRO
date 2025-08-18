using Microsoft.AspNetCore.Mvc;
using SecondApp.Practise.Models;

namespace SecondApp.Practise.Controllers
{
    public class CarController : Controller
    {
        private List<Car> cars = new()
        {
           new Car{Id=1,Name="Camry",ModelId=1},
           new Car{Id=2,Name="Accord",ModelId=1},
           new Car{Id=3,Name="Focus",ModelId=1},
        };
        public IActionResult Index()
        {

            return View();
        }
        public IActionResult Detail(int? id)
        {
            var car = cars.FirstOrDefault(c => c.Id == id);
            if (car is null)
            {
                return NotFound();
            }
            return View(car);
        }
    }
}
