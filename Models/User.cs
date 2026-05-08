using System.ComponentModel.DataAnnotations;
namespace Hospital_Management.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Username { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } // Admin / Doctor / Patient
    }
}
