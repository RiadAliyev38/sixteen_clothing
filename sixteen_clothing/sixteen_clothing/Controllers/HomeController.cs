using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using sixteen_clothing.DAL;
using sixteen_clothing.Models;
using sixteen_clothing.ViewModels;

namespace sixteen_clothing.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            HomeVM homeVM = new HomeVM
            {

                Products = _context.Products.ToList()
            };

            return View(homeVM);
        }
        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contacts()
        {
            return View();
        }

    }
}
