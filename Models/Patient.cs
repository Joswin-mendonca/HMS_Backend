using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hospital_Management.Models
{
    public class Patient
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public int Age { get; set; }

        public string Gender { get; set; }

        [Required]
        public string Contact { get; set; }

        // LINK PATIENT WITH USER
        [ForeignKey("User")]
        public int UserId { get; set; }

        public User? User { get; set; }
    }
}