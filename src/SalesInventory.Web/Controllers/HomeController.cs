using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Infrastructure.Identity;

namespace SalesInventory.Web.Controllers
{
    [Authorize]
    public class HomeController(UserManager<ApplicationUser> userManager) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Login", "Account");

            if (await userManager.IsInRoleAsync(user, "Admin") ||
                await userManager.IsInRoleAsync(user, "Manager"))
            {
                return RedirectToAction("Index", "Dashboard");
            }

            // Employee
            return View("Index");
        }
    }
}
