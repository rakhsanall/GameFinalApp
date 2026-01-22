using GameFinalApp.Contexts;
using GameFinalApp.Models;
using GameFinalApp.ViewModels.Category;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameFinalApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController(AppDbContext _context) : Controller
    {
        
        public async Task< IActionResult> Index()
        {
            List<CategoryGetVM> categoryVMs = await _context.Categories.Select(category => new CategoryGetVM()
            {
                Id = category.Id,
                Name = category.Name
            }).ToListAsync();
            return View(categoryVMs);
        }

     
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CategoryCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            Category category = new()
            {
                Name = model.Name
            };
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);
            if (category is not { })
            {
                return NotFound();
            }
            CategoryUpdateVM model = new()
            {
                Name = category.Name

            };

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Update(CategoryUpdateVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var category=_context.Categories.FirstOrDefault(x => x.Id == model.Id);
            if(category is not { })
            {
                return NotFound();
            }
            category.Name = model.Name;
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Delete(int id)
        {
            var foundCategory = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);
            if(foundCategory is not { })
            {
                return NotFound();
            }
            _context.Categories.Remove(foundCategory);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
