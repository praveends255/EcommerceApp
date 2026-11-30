using System.ComponentModel.DataAnnotations;

namespace EcommerceApp.Models.Users
{
    public class RegisterViewModel
    {
        [Required]
        public string FullName { get; set; } = string.Empty;
        [EmailAddress]
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password {  get; set; } = string.Empty;
        [Required]
        [Compare("Password")]
        public string ConfirmPassword {  get; set; } = string.Empty;
        [Required]
        public string Address {  get; set; } = string.Empty;
        [Required]
        public string City { get; set; } = string.Empty;
    }
}
