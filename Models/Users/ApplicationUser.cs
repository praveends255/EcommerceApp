using Microsoft.AspNetCore.Identity;
using EcommerceApp.Models.Cart;

namespace EcommerceApp.Models.Users
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

        public EcommerceApp.Models.Cart.Cart Cart { get; set; } = null!;
    }
}
