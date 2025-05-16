using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WineFinder.Models;

namespace WineFinder.Services.Interfaces
{
    internal interface IAuthService
    {
        Task<bool> RegisterUserAsync(string username, string email,  string password);
        Task<User> LoginAsync(string usernameOrEmail, string password);
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        Task LogoutAsync();
        Task<User> GetCurrentUserAsync();
        bool IsAuthenticated();


    }
}
