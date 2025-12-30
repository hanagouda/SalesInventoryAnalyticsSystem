using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalesInventory.Core.DTOs;
using SalesInventory.Core.Entities;
using SalesInventory.Core.Services;
using SalesInventory.Infrastructure.Data;
using SalesInventory.Infrastructure.Identity;
using SalesInventory.Infrastructure.Interfaces;
using SalesInventory.Infrastructure.Services;
using System.Threading.Tasks;

namespace SalesInventory.Web.Controllers
{
    public class AccountController(UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager, IUserService userService) : Controller
    {
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]  
        public async Task<IActionResult> Register(RegisterDto registerDto)  
        {

            if (!ModelState.IsValid)  
            {
                return View(registerDto);
            }

            var result = await userService.RegisterAsync(registerDto);

            if (result.Succeeded)
                return RedirectToAction("Index", "Home");

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(registerDto);
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {

            if (!ModelState.IsValid)
                return View(loginDto);

            var result = await userService.LoginAsync(loginDto);

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Invalid login attempt");
                return View(loginDto);
            }

            var user = await userService.GetUserByEmailAsync(loginDto.Email);

            if (await userManager.IsInRoleAsync(user, "Admin") ||
                await userManager.IsInRoleAsync(user, "Manager"))
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await userService.LogoutAsync(); 
            return RedirectToAction("Login");
        }
    }
}
