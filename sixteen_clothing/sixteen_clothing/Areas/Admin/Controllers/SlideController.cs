using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sixteen_clothing.DAL;
using sixteen_clothing.Models;

namespace sixteen_clothing.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SlideController : Controller
    {
        public readonly AppDbContext _context;
        public SlideController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<ActionResult> Index()
        {
            List<Slide> slides = await _context.Sliders.ToListAsync();
            return View(slides);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<ActionResult> Create(Slide slide)
        {


            if (!ModelState.IsValid)
            {
                return View(slide);
            }

            if (!slide.Photo.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("Photo", "Fayl uygun formatda deyil");
                return View(slide);
            }

            if (slide.Photo.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("Photo", "Faylin hecmi uygun deyil");
                return View(slide);
            }


            string fileName = String.Concat(Guid.NewGuid().ToString(), slide.Photo.FileName);
            string path = "C:\\Users\\riada\\OneDrive\\Masaüstü\\sixteen_clothing\\sixteen_clothing\\sixteen_clothing\\wwwroot\\admin\\images\\" + fileName;
            FileStream fileStream = new(path, FileMode.Create);
            await slide.Photo.CopyToAsync(fileStream);
            fileStream.Close();
            slide.Image = fileName;




            await _context.Sliders.AddAsync(slide);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
