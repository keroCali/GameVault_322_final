using final_proje.Data;
using final_proje.Models;
using final_proje.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace final_proje.Controllers
{
    [Authorize]
    public class LibraryController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public LibraryController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string? statusFilter, string? platformFilter, int? genreFilter)
        {
            var userId = _userManager.GetUserId(User);

            var query = _context.UserGames
                .Include(ug => ug.Game)
                    .ThenInclude(g => g!.Genre)
                .Where(ug => ug.UserId == userId);

            if (!string.IsNullOrEmpty(statusFilter) && Enum.TryParse<GameStatus>(statusFilter, out var status))
            {
                query = query.Where(ug => ug.Status == status);
            }
            if (!string.IsNullOrEmpty(platformFilter))
            {
                query = query.Where(ug => ug.Game!.Platform.Contains(platformFilter));
            }
            if (genreFilter.HasValue)
            {
                query = query.Where(ug => ug.Game!.GenreId == genreFilter.Value);
            }

            var userGames = await query.OrderByDescending(ug => ug.AddedDate).ToListAsync();
            var allUserGames = await _context.UserGames.Where(ug => ug.UserId == userId).ToListAsync();

            var viewModel = new LibraryViewModel
            {
                UserGames = userGames,
                StatusFilter = statusFilter,
                PlatformFilter = platformFilter,
                GenreFilter = genreFilter,
                Genres = await _context.Genres.OrderBy(g => g.Name).ToListAsync(),
                TotalGames = allUserGames.Count,
                CompletedGames = allUserGames.Count(ug => ug.Status == GameStatus.Completed),
                PlayingGames = allUserGames.Count(ug => ug.Status == GameStatus.Playing)
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddGame(int gameId)
        {
            var userId = _userManager.GetUserId(User);

            var exists = await _context.UserGames
                .AnyAsync(ug => ug.UserId == userId && ug.GameId == gameId);

            if (!exists)
            {
                var userGame = new UserGame
                {
                    UserId = userId!,
                    GameId = gameId,
                    Status = GameStatus.Backlog,
                    AddedDate = DateTime.UtcNow
                };
                _context.UserGames.Add(userGame);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Oyun kütüphanenize eklendi!";
            }
            else
            {
                TempData["Warning"] = "Bu oyun zaten kütüphanenizde!";
            }

            return RedirectToAction("Details", "Games", new { id = gameId });
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var userGame = await _context.UserGames
                .Include(ug => ug.Game)
                    .ThenInclude(g => g!.Genre)
                .FirstOrDefaultAsync(ug => ug.Id == id && ug.UserId == userId);

            if (userGame == null) return NotFound();

            return View(userGame);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GameStatus status, int? rating, string? notes)
        {
            var userId = _userManager.GetUserId(User);
            var userGame = await _context.UserGames
                .FirstOrDefaultAsync(ug => ug.Id == id && ug.UserId == userId);

            if (userGame == null) return NotFound();

            userGame.Status = status;
            userGame.Rating = rating;
            userGame.Notes = notes;

            _context.Update(userGame);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Oyun bilgileri güncellendi!";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var userGame = await _context.UserGames
                .Include(ug => ug.Game)
                    .ThenInclude(g => g!.Genre)
                .FirstOrDefaultAsync(ug => ug.Id == id && ug.UserId == userId);

            if (userGame == null) return NotFound();

            return View(userGame);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            var userId = _userManager.GetUserId(User);
            var userGame = await _context.UserGames
                .FirstOrDefaultAsync(ug => ug.Id == id && ug.UserId == userId);

            if (userGame != null)
            {
                _context.UserGames.Remove(userGame);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Oyun kütüphanenizden kaldırıldı!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
