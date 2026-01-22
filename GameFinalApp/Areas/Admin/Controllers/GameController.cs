using GameFinalApp.Contexts;
using GameFinalApp.Helpers;
using GameFinalApp.Models;
using GameFinalApp.ViewModels.Category;
using GameFinalApp.ViewModels.Game;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameFinalApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class GameController(AppDbContext _context,IWebHostEnvironment _environment) : Controller
    {
        public async Task<IActionResult> Index()
        {
            List<GameGetVM> gameVMs = await _context.Games.Select(game => new GameGetVM()
            {
                Id = game.Id,
                Name = game.Name,
                CategoryName = game.Category.Name,
                Price = game.Price,
                ImageUrl = game.ImageUrl

            }).ToListAsync();
            return View(gameVMs);
        }
        public async Task<IActionResult> Create()
        {
            var categories =await _context.Categories.ToListAsync();
            ViewBag.Categories = categories;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(GameCreateVM model)
        {
            var categories =await _context.Categories.ToListAsync();
            ViewBag.Categories = categories;
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            
            string folderPath = Path.Combine(_environment.WebRootPath, "assets", "images");
            var uniqueName=await model.Image.FileUploadAsync(folderPath);
            Game game = new()
            {
                Name = model.Name,
                CategoryId=model.CategoryId,
                Price=model.Price,
                ImageUrl=uniqueName

            };
            await _context.Games.AddAsync(game);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var foundGame = await _context.Games.FirstOrDefaultAsync(x => x.Id == id);
            if (foundGame is not { })
            {
                return NotFound();
            }
            _context.Games.Remove(foundGame);
            await _context.SaveChangesAsync();

            string folderPath = Path.Combine(_environment.WebRootPath, "assets", "images");
            string imagePath = Path.Combine(folderPath, foundGame.ImageUrl);
            if (System.IO.File.Exists(imagePath))
            {
                System.IO.File.Delete(imagePath);

            }
      
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Update(int id)
        {
            var categories = await _context.Categories.ToListAsync();
            ViewBag.Categories = categories;
            var game = await _context.Games.FirstOrDefaultAsync(x => x.Id == id);
            if (game is not { })
            {
                return NotFound();
            }
            GameUpdateVM model = new()
            {
                Name = game.Name,
                Price=game.Price,
                CategoryId=game.CategoryId

            };

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Update(GameUpdateVM model)
        {
            var categories = await _context.Categories.ToListAsync();
            ViewBag.Categories = categories;
            if (!ModelState.IsValid)
            {
                return View(model);
            }
          
          
            var game = _context.Games.FirstOrDefault(x => x.Id == model.Id);
            if (game is not { })
            {
                return NotFound();
            }
            if (model.Image is { })
            {
                string folderPath = Path.Combine(_environment.WebRootPath, "assets", "images");
                var uniqueName = await model.Image.FileUploadAsync(folderPath);
                string imagePath = Path.Combine(folderPath, game.ImageUrl);
                game.ImageUrl = uniqueName;
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);

                }
            }
            game.Name = model.Name;          
            game.Price = model.Price;
            game.CategoryId = model.CategoryId;

            _context.Games.Update(game);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }
    }
}
