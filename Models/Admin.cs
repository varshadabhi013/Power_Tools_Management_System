using System.ComponentModel.DataAnnotations;

namespace Power_Tools_Management_System.Models
{
    public class Admin
    {
        public int AdminId { get; set; }

        [Required(ErrorMessage = "Enter Username")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Enter Password")]
        public string PasswordHash { get; set; }

        public string? Email { get; set; }
    }
}