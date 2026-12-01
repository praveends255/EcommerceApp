using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using EcommerceApp.Models.Users;
using EcommerceApp.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApp.Controllers
{
    [Authorize(Roles="admin")]
    [AutoValidateAntiforgeryToken]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        
        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users.ToListAsync();

            List<UserListViewModel> userList = new List<UserListViewModel>();

            foreach(var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var userModel = new UserListViewModel
                { User = user,
                  Roles = roles
                };

                userList.Add(userModel);
                
            }

            return View(userList);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeRole(string UserId, string NewRole)
        {
            var user = await _userManager.FindByIdAsync(UserId);

            if(user == null)
            {
                return NotFound();
            }
            if(NewRole != "client" && NewRole != "seller")
            {
                return BadRequest();
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            if(currentRoles.Contains("admin"))
            {
                return BadRequest();
            }
            if(currentRoles.Contains(NewRole))
            {
                return RedirectToAction("Users");
            }

            var addRole = await _userManager.AddToRoleAsync(user, NewRole);

            if(!addRole.Succeeded)
            {
                return BadRequest();
            }

            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);

            if (!removeResult.Succeeded)
            {
                var rollBackResult = await _userManager.RemoveFromRoleAsync(user, NewRole);
                if(!rollBackResult.Succeeded)
                {
                    // Log rollback failure
                }
                return BadRequest();
            }

            return RedirectToAction("Users");
        }

        [HttpPost]

        public async Task<IActionResult> DeleteUser(string UserId)
        {
            var user = await _userManager.FindByIdAsync(UserId);

            if(user == null)
            {
                return NotFound();
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            if(currentRoles.Contains("admin"))
            {
                return BadRequest();
            }

            var result = await _userManager.DeleteAsync(user);

            if(!result.Succeeded)
            {
                return BadRequest();
            }

            return RedirectToAction("Users");
        }
    }
}
