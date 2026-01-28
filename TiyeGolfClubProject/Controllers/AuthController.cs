using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TiyeGolfClubProject.Models;
using TiyeGolfClubProject.ViewModels.AuthViewModels;

namespace TiyeGolfClubProject.Controllers
{
    public class AuthController(UserManager<AppUser> _userManager, SignInManager<AppUser> _signInManager, RoleManager<IdentityRole> _roleManager) : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVm vm)
        {
            if(!ModelState.IsValid)
            {
                return View(vm);
            }

            var user = await _userManager.FindByEmailAsync(vm.EmailAddress);

            if(user is null)
            {
                ModelState.AddModelError("", "Email or Password was wrong!");
                return View(vm);
            }

            var checkUser = await _signInManager.PasswordSignInAsync(user, vm.Password, false, true);
            
            if(!checkUser.Succeeded)
            {
                ModelState.AddModelError("", "Email or Password was wrong!");
                return View(vm);
            }

            return RedirectToAction("Index", "Home");

        }

        public IActionResult Register()
        {
            return View();
        }

        public async Task<IActionResult> Register(RegisterVm vm)
        {
            if(!ModelState.IsValid)
            {
                return View(vm);
            }

            AppUser newUser = new()
            {
                Email = vm.EmailAddress,
                FullName = vm.FullName,
                UserName = vm.Username
            };

            var result  =  await _userManager.CreateAsync(newUser, vm.Password);

            if(!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(vm);
            }

            await _userManager.AddToRoleAsync(newUser, "Member");

            await _signInManager.SignInAsync(newUser, false);

            return RedirectToAction("Index", "Home");

        }
    }
}
