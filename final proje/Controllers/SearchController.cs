using final_proje.Data;
using final_proje.Models;
using final_proje.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace final_proje.Controllers
{
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SearchController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? q, string type = "games")
        {
            var viewModel = new SearchViewModel
            {
                Query = q,
                SearchType = type
            };

            if (!string.IsNullOrWhiteSpace(q))
            {
                if (type == "users")
                {
                    viewModel.Users = await _context.Users
                        .OfType<ApplicationUser>()
                        .Where(u => u.UserName!.Contains(q) || (u.DisplayName != null && u.DisplayName.Contains(q)))
                        .Take(20)
                        .ToListAsync();
                }
                else
                {
                    viewModel.Games = await _context.Games
                        .Include(g => g.Genre)
                        .Where(g => g.Title.Contains(q) || (g.Description != null && g.Description.Contains(q)))
                        .Take(30)
                        .ToListAsync();
                }
            }

            return View(viewModel);
        }
    }
}
