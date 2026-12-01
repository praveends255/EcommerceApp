using EcommerceApp.Data;
using EcommerceApp.Models.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EcommerceApp.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existingUser = await _userManager.FindByEmailAsync(model.Email);

                if(existingUser != null)
                {
                    ModelState.AddModelError("Email", "Email is already Registered.");
                    return View(model);
                }

                ApplicationUser user = new ApplicationUser();

                user.FullName = model.FullName;
                user.Email = model.Email;
                user.UserName = model.Email;
                user.Address = model.Address;
                user.City = model.City;

                var result = await _userManager.CreateAsync(user, model.Password);
                

                if(result.Succeeded)
                {
                    var roleResult = await _userManager.AddToRoleAsync(user, "client");
                    if (roleResult.Succeeded)
                    {
                        return RedirectToAction("Login");
                    }
                    foreach(var error in roleResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }

                foreach(var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

            }

            return View(model);
        }

        [HttpGet]

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if(ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, false, false);

                if(result.Succeeded)
                {
                    return RedirectToAction("Index", "Store");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Please check your credentials.");
                }
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {

            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Store");
        }
    
    }
}
