using System.ComponentModel.DataAnnotations;

namespace EcommerceApp.Models.Users
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email {  get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
