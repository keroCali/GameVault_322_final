namespace final_proje.Models.ViewModels
{
    public class ProfileViewModel
    {
        public ApplicationUser User { get; set; } = null!;
        public List<UserGame> UserGames { get; set; } = new List<UserGame>();
        public int TotalGames { get; set; }
        public int CompletedGames { get; set; }
        public int PlayingGames { get; set; }
        public double AverageRating { get; set; }
    }
}
