using Microsoft.AspNetCore.Identity;
using SalesInventory.Core.DTOs;
using SalesInventory.Infrastructure.Identity;
using SalesInventory.Core.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesInventory.Infrastructure.Interfaces
{
    public interface IUserService
    {
        Task<SignInResult> LoginAsync(LoginDto loginDto);
        Task<IdentityResult> RegisterAsync(RegisterDto registerDto);
        Task LogoutAsync();
        Task<ApplicationUser?> GetUserByEmailAsync(string email);
    }
}
