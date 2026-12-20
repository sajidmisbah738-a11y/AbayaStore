
using System.ComponentModel.DataAnnotations;

namespace AbayaStore.Models
{
    public class AdminUser
    {
        public int AdminUserId { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;
    }
}
