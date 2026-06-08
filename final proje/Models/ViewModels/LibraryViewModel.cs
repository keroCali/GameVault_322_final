namespace final_proje.Models.ViewModels
{
    public class LibraryViewModel
    {
        public List<UserGame> UserGames { get; set; } = new List<UserGame>();
        public string? StatusFilter { get; set; }
        public string? PlatformFilter { get; set; }
        public int? GenreFilter { get; set; }
        public List<Genre> Genres { get; set; } = new List<Genre>();

        // İstatistikler
        public int TotalGames { get; set; }
        public int CompletedGames { get; set; }
        public int PlayingGames { get; set; }
    }
}
