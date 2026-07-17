using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentRecordsMVC.Data;

namespace StudentRecordsMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["StudentCount"] = await _context.Students.CountAsync();
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}