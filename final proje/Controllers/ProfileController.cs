using final_proje.Data;
using final_proje.Models;
using final_proje.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace final_proje.Controllers
{
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var user = await _context.Users
                .OfType<ApplicationUser>()
                .FirstOrDefaultAsync(u => u.UserName == id);

            if (user == null) return NotFound();

            var userGames = await _context.UserGames
                .Include(ug => ug.Game)
                    .ThenInclude(g => g!.Genre)
                .Where(ug => ug.UserId == user.Id)
                .OrderByDescending(ug => ug.AddedDate)
                .ToListAsync();

            var ratedGames = userGames.Where(ug => ug.Rating.HasValue).ToList();

            var viewModel = new ProfileViewModel
            {
                User = user,
                UserGames = userGames,
                TotalGames = userGames.Count,
                CompletedGames = userGames.Count(ug => ug.Status == GameStatus.Completed),
                PlayingGames = userGames.Count(ug => ug.Status == GameStatus.Playing),
                AverageRating = ratedGames.Any() ? ratedGames.Average(ug => (double)ug.Rating!) : 0
            };

            return View(viewModel);
        }
    }
}
