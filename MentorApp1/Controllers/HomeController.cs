using MentorApp1.Data;
using MentorApp1.Models;
using MentorApp1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace MentorApp1.Controllers
{
    public class HomeController : Controller
    {
        private readonly MentorAppDbContext _context;
        public HomeController(MentorAppDbContext context)
        {
            context = _context;
        }
        public async Task <IActionResult> Index()
        {
            var hero = await _context.Heroes.FirstOrDefaultAsync();
            if (hero is null)
            {
                return NotFound();
            }
            HomeVm homeVm = new HomeVm()
            {
                Hero=hero
            };
            return View(homeVm);
        }

       
    }
}
