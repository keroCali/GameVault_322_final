using final_proje.Data;
using final_proje.Models;
using final_proje.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace final_proje.Controllers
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
            var viewModel = new HomeViewModel
            {
                TotalGames = await _context.Games.CountAsync(),
                TotalUsers = await _context.Users.CountAsync(),
                TotalLibraryEntries = await _context.UserGames.CountAsync(),
                RecentGames = await _context.Games
                    .Include(g => g.Genre)
                    .OrderByDescending(g => g.Id)
                    .Take(6)
                    .ToListAsync(),
                TopRatedGames = await _context.Games
                    .Include(g => g.Genre)
                    .Where(g => g.UserGames.Any(ug => ug.Rating != null))
                    .OrderByDescending(g => g.UserGames.Where(ug => ug.Rating != null).Average(ug => (double)ug.Rating!))
                    .Take(6)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
