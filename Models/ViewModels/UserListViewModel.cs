using EcommerceApp.Models.Users;

namespace EcommerceApp.Models.ViewModels
{
    public class UserListViewModel
    {
        public required ApplicationUser User { get; set; }

        public IList<string> Roles { get; set; } = new List<string>();
    }
}
