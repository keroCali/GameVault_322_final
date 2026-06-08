using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace final_proje.Models
{
    public class Game
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Oyun adı gereklidir.")]
        [StringLength(200)]
        [Display(Name = "Oyun Adı")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Platform gereklidir.")]
        [StringLength(50)]
        [Display(Name = "Platform")]
        public string Platform { get; set; } = string.Empty;

        [Display(Name = "Kapak Görseli URL")]
        [StringLength(500)]
        public string? CoverImageUrl { get; set; }

        [Display(Name = "Çıkış Yılı")]
        [Range(1970, 2030, ErrorMessage = "Geçerli bir yıl giriniz.")]
        public int? ReleaseYear { get; set; }

        [Required(ErrorMessage = "Tür seçimi gereklidir.")]
        [Display(Name = "Tür")]
        public int GenreId { get; set; }

        [ForeignKey("GenreId")]
        public Genre? Genre { get; set; }

        [Display(Name = "API Oyun ID")]
        public int? ApiGameId { get; set; }

        public ICollection<UserGame> UserGames { get; set; } = new List<UserGame>();
    }
}
