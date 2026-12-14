using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace LoginPage.Models
{
    public class EditUser
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        public string? PhoneNo { get; set; }

        public DateOnly? DOB { get; set; }

        public IFormFile? ProfileImageFile { get; set; }

        public string? ProfileImage { get; set; }
    }
}
