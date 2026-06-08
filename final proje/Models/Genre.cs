using System.ComponentModel.DataAnnotations;

namespace final_proje.Models
{
    public class Genre
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tür adı gereklidir.")]
        [StringLength(50)]
        [Display(Name = "Tür")]
        public string Name { get; set; } = string.Empty;

        public ICollection<Game> Games { get; set; } = new List<Game>();
    }
}
