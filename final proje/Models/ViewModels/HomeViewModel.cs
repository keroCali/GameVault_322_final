namespace final_proje.Models.ViewModels
{
    public class HomeViewModel
    {
        public int TotalGames { get; set; }
        public int TotalUsers { get; set; }
        public int TotalLibraryEntries { get; set; }
        public List<Game> RecentGames { get; set; } = new List<Game>();
        public List<Game> TopRatedGames { get; set; } = new List<Game>();
    }
}
