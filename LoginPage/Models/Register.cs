using System.ComponentModel.DataAnnotations;

namespace LoginPage.Models
{
    public class Register
    {
        [Required(ErrorMessage = "Name is Required")]
        public string Name {  get; set; }
        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is Required")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Password is Required")]
        [Compare("Password", ErrorMessage="Passwords do not match.")]
        public string ConfirmPassword { get; set; }
        
        public DateOnly? DOB {  get; set; }
        public string? PhoneNo { get; set; }


    }
}
