using BackendInto1.Models;
using BackendInto1.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BackendInto1.Controllers
{
    public class HomeController1 : Controller
    {
        public IActionResult Index()
        {
            Group group = new Group();
            group.Id = 1;
            group.Name = "Pb";
            group.No = 305;

            Student student = new Student();
            student.Name = "Vusal";
            student.Id = 1;
            student.Age = 12;
            HomeVm homevm = new HomeVm
            {
                Group=group,
                Student=student
            };
            ViewData["Message"] = "Selamun Aleykum Dunya";
            ViewBag.Message = "Selamun Aleykum Dunya";
            TempData["Mesage"] = "You always more than enough";
           ViewBag.Students = new List<Student>()
           {
               student,
               new Student()
               {
                   Id=2,
                   Name="Jane Smith",
                   Age=34
               }
           };
            return RedirectToAction("About","Home");


        }
        public IActionResult About()
        {
            return Content("What about us?");
        }
    }
}
