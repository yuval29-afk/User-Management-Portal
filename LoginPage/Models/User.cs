using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoginPage.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; } = string.Empty;

        public string? PhoneNo { get; set; }
        [Column(TypeName = "date")]
        public DateOnly? DOB { get; set; }

        public string? ProfileImage { get; set; }

        public string Role { get; set; } = "User";
    }
}
