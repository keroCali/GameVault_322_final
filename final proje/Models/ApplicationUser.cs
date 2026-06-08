using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace final_proje.Models
{
    public class ApplicationUser : IdentityUser
    {
        [StringLength(100)]
        [Display(Name = "Görünen Ad")]
        public string? DisplayName { get; set; }

        [Display(Name = "Kayıt Tarihi")]
        public DateTime JoinDate { get; set; } = DateTime.UtcNow;

        public ICollection<UserGame> UserGames { get; set; } = new List<UserGame>();
    }
}
