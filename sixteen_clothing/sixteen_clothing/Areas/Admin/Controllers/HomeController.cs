using Microsoft.AspNetCore.Mvc;
using sixteen_clothing.DAL;
using sixteen_clothing.Models;

namespace sixteen_clothing.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public HomeController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        
        public IActionResult Table()
        {
            var products = _context.Products.ToList();
            return View(products);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (!ModelState.IsValid)
                return View(product);

            if (product.Photo == null)
            {
                ModelState.AddModelError("Photo", "Şəkil seçilməlidir");
                return View(product);
            }

            if (!product.Photo.ContentType.Contains("image"))
            {
                ModelState.AddModelError("Photo", "Yalnız şəkil faylı");
                return View(product);
            }

            if (product.Photo.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("Photo", "Maksimum 2MB");
                return View(product);
            }

            string fileName = Guid.NewGuid() + product.Photo.FileName;
            string path = Path.Combine(_env.WebRootPath, "admin/images", fileName);

            using (FileStream stream = new(path, FileMode.Create))
            {
                product.Photo.CopyTo(stream);
            }

            product.ImagePath = fileName;

            _context.Products.Add(product);
            _context.SaveChanges();

            return RedirectToAction(nameof(Table));
        }

        public IActionResult Detail(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            return View(product);
        }

        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            var dbProduct = _context.Products.Find(product.Id);
            if (dbProduct == null) return NotFound();

            if (!ModelState.IsValid)
                return View(product);

            if (product.Photo != null)
            {
                string fileName = Guid.NewGuid() + product.Photo.FileName;
                string path = Path.Combine(_env.WebRootPath, "admin/images", fileName);

                using (FileStream stream = new(path, FileMode.Create))
                {
                    product.Photo.CopyTo(stream);
                }

                dbProduct.ImagePath = fileName;
            }

            dbProduct.Title = product.Title;
            dbProduct.Price = product.Price;
            dbProduct.Description = product.Description;

            _context.SaveChanges();

            return RedirectToAction(nameof(Table));
        }

        
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            _context.SaveChanges();

            return RedirectToAction(nameof(Table));
        }
    }
}
