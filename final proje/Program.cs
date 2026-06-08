using final_proje.Data;
using final_proje.Models;
using final_proje.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient<FreeToGameService>();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = true;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/Login";
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();

    if (!dbContext.Games.Any())
    {
        try
        {
            var freeToGameService = scope.ServiceProvider.GetRequiredService<FreeToGameService>();
            var topGames = freeToGameService.GetTopGamesAsync(100).GetAwaiter().GetResult();

            if (topGames.Any())
            {
                var existingGenres = dbContext.Genres.ToList();

                foreach (var apiGame in topGames)
                {
                    var genreName = string.IsNullOrWhiteSpace(apiGame.Genre) ? "Diğer" : apiGame.Genre;
                    var genre = existingGenres.FirstOrDefault(g => g.Name.Equals(genreName, StringComparison.OrdinalIgnoreCase));
                    if (genre == null)
                    {
                        genre = new Genre { Name = genreName };
                        dbContext.Genres.Add(genre);
                        dbContext.SaveChanges();
                        existingGenres.Add(genre);
                    }

                    var platform = apiGame.Platform;
                    if (platform.Contains("PC", StringComparison.OrdinalIgnoreCase)) platform = "PC";
                    else if (platform.Contains("PlayStation", StringComparison.OrdinalIgnoreCase)) platform = "PlayStation";
                    else if (platform.Contains("Xbox", StringComparison.OrdinalIgnoreCase)) platform = "Xbox";
                    else if (platform.Contains("Nintendo", StringComparison.OrdinalIgnoreCase)) platform = "Nintendo";
                    else if (platform.Contains("Mobile", StringComparison.OrdinalIgnoreCase) || platform.Contains("Android", StringComparison.OrdinalIgnoreCase) || platform.Contains("iOS", StringComparison.OrdinalIgnoreCase)) platform = "Mobile";
                    else platform = "Other";

                    var game = new Game
                    {
                        ApiGameId = apiGame.Id,
                        Title = apiGame.Title,
                        Description = apiGame.Short_Description,
                        Platform = platform,
                        CoverImageUrl = apiGame.Thumbnail,
                        GenreId = genre.Id,
                        ReleaseYear = ParseYear(apiGame.Release_Date)
                    };

                    dbContext.Games.Add(game);
                }
                dbContext.SaveChanges();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error seeding top 100 games on startup: {ex.Message}");
        }
    }

    int? ParseYear(string dateStr)
    {
        if (string.IsNullOrWhiteSpace(dateStr)) return null;
        if (DateTime.TryParse(dateStr, out var date))
        {
            return date.Year;
        }
        if (dateStr.Length >= 4 && int.TryParse(dateStr.Substring(0, 4), out var year))
        {
            return year;
        }
        return null;
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
