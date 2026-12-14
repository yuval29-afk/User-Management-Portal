using System.ComponentModel.DataAnnotations;

namespace LoginPage.Models
{
    public class ForgotPassword
    {
        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}