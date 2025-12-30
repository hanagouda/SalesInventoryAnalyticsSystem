using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SalesInventory.Core.DTOs;
using SalesInventory.Infrastructure.Identity;
using SalesInventory.Infrastructure.Data;
using SalesInventory.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesInventory.Infrastructure.Services
{
    public class UserService(UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager) :  IUserService
    {
        public async Task<SignInResult> LoginAsync(LoginDto loginDto)
        {
            return await signInManager.PasswordSignInAsync(
            loginDto.Email,
            loginDto.Password,
            loginDto.RememberMe,
            lockoutOnFailure: false
        );
        }

        public async Task<IdentityResult> RegisterAsync(RegisterDto registerDto)
        {
            var user = new ApplicationUser
            {
                FullName = registerDto.FullName,
                UserName = registerDto.Email,
                UserType = "Employee",
                Email = registerDto.Email,
                EmailConfirmed = false
            };

            var result = await userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded)
                return result;

            await userManager.AddToRoleAsync(user, "Employee");

            return result;
        }

        public async Task LogoutAsync()
        {
            await signInManager.SignOutAsync();
        }

        public async Task<ApplicationUser?> GetUserByEmailAsync(string email)
        {
            return await userManager.FindByEmailAsync(email);
        }
    }
}
