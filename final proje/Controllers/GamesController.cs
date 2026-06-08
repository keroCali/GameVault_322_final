using final_proje.Data;
using final_proje.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace final_proje.Controllers
{
    [Authorize]
    public class GamesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GamesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, int? genreFilter, string platformFilter)
        {
            var query = _context.Games.Include(g => g.Genre).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(g => g.Title.Contains(searchString) || (g.Description != null && g.Description.Contains(searchString)));
            }

            if (genreFilter.HasValue)
            {
                query = query.Where(g => g.GenreId == genreFilter.Value);
            }

            if (!string.IsNullOrEmpty(platformFilter))
            {
                query = query.Where(g => g.Platform.Contains(platformFilter));
            }

            var games = await query.OrderByDescending(g => g.Id).ToListAsync();

            ViewBag.SearchString = searchString;
            ViewBag.GenreFilter = genreFilter;
            ViewBag.PlatformFilter = platformFilter;

            var genres = await _context.Genres.OrderBy(g => g.Name).ToListAsync();
            ViewBag.Genres = new SelectList(genres, "Id", "Name", genreFilter);
            ViewBag.Platforms = GetPlatforms();

            return View(games);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var game = await _context.Games
                .Include(g => g.Genre)
                .Include(g => g.UserGames)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (game == null) return NotFound();

            var userName = User.Identity?.Name;
            var userId = !string.IsNullOrEmpty(userName) ? _context.Users.FirstOrDefault(u => u.UserName == userName)?.Id : null;
            if (userId != null)
            {
                ViewBag.IsInLibrary = await _context.UserGames.AnyAsync(ug => ug.UserId == userId && ug.GameId == game.Id);
            }
            else
            {
                ViewBag.IsInLibrary = false;
            }

            return View(game);
        }

        public IActionResult Create()
        {
            ViewBag.Genres = new SelectList(_context.Genres.OrderBy(g => g.Name), "Id", "Name");
            ViewBag.Platforms = GetPlatforms();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Description,Platform,CoverImageUrl,ReleaseYear,GenreId")] Game game)
        {
            if (ModelState.IsValid)
            {
                _context.Add(game);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Oyun başarıyla eklendi!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Genres = new SelectList(_context.Genres.OrderBy(g => g.Name), "Id", "Name", game.GenreId);
            ViewBag.Platforms = GetPlatforms();
            return View(game);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var game = await _context.Games.FindAsync(id);
            if (game == null) return NotFound();

            ViewBag.Genres = new SelectList(_context.Genres.OrderBy(g => g.Name), "Id", "Name", game.GenreId);
            ViewBag.Platforms = GetPlatforms();
            return View(game);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Platform,CoverImageUrl,ReleaseYear,GenreId")] Game game)
        {
            if (id != game.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(game);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Oyun başarıyla güncellendi!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GameExists(game.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Genres = new SelectList(_context.Genres.OrderBy(g => g.Name), "Id", "Name", game.GenreId);
            ViewBag.Platforms = GetPlatforms();
            return View(game);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var game = await _context.Games
                .Include(g => g.Genre)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (game == null) return NotFound();

            return View(game);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var game = await _context.Games.FindAsync(id);
            if (game != null)
            {
                _context.Games.Remove(game);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Oyun başarıyla silindi!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool GameExists(int id)
        {
            return _context.Games.Any(e => e.Id == id);
        }

        private List<SelectListItem> GetPlatforms()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "PC", Text = "PC" },
                new SelectListItem { Value = "PlayStation", Text = "PlayStation" },
                new SelectListItem { Value = "Xbox", Text = "Xbox" },
                new SelectListItem { Value = "Nintendo", Text = "Nintendo" },
                new SelectListItem { Value = "Mobile", Text = "Mobile" },
                new SelectListItem { Value = "Other", Text = "Diğer" }
            };
        }
    }
}
