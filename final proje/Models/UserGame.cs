using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace final_proje.Models
{
    public class UserGame
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        [Required]
        public int GameId { get; set; }

        [ForeignKey("GameId")]
        public Game? Game { get; set; }

        [Display(Name = "Durum")]
        public GameStatus Status { get; set; } = GameStatus.Backlog;

        [Display(Name = "Puan")]
        [Range(1, 10, ErrorMessage = "Puan 1-10 arasında olmalıdır.")]
        public int? Rating { get; set; }

        [Display(Name = "Notlar")]
        [StringLength(500)]
        public string? Notes { get; set; }

        [Display(Name = "Eklenme Tarihi")]
        public DateTime AddedDate { get; set; } = DateTime.UtcNow;
    }
}
