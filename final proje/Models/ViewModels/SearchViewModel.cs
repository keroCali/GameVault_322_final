namespace final_proje.Models.ViewModels
{
    public class SearchViewModel
    {
        public string? Query { get; set; }
        public string SearchType { get; set; } = "games"; // "games" or "users"
        public List<Game> Games { get; set; } = new List<Game>();
        public List<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
    }
}
