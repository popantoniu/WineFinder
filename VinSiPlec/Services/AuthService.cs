using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VinSiPlec.Models;

namespace VinSiPlec.Services
{
    public class AuthService
    {
        private readonly DatabaseService _database;

        public AuthService(DatabaseService database)
        {
            _database = database;
        }

        public async Task<User> LoginAsync(string username, string password)
        {
            try
            {
                var user = await _database.AuthenticateUserAsync(username, password);
                if (user != null)
                {
                    App.CurrentUser = user; // Set the current user
                }
                return user;
            }
            catch (Exception ex)
            {
                throw new Exception($"Login failed: {ex.Message}");
            }
        }

        public async Task<bool> RegisterAsync(string username, string email, string password, string role = "User")
        {
            try
            {
                return await _database.RegisterUserAsync(username, email, password, role);
            }
            catch (Exception ex)
            {
                throw new Exception($"Registration failed: {ex.Message}");
            }
        }

        public async Task<bool> IsUsernameAvailableAsync(string username)
        {
            try
            {
                var existingUser = await _database.GetUserAsync(username);
                return existingUser == null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error checking username availability: {ex.Message}");
            }
        }

        public async Task<bool> IsEmailAvailableAsync(string email)
        {
            try
            {
                var existingUser = await _database.GetUserByEmailAsync(email);
                return existingUser == null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error checking email availability: {ex.Message}");
            }
        }

        public void Logout()
        {
            App.CurrentUser = null;
        }

        public bool IsUserLoggedIn()
        {
            return App.CurrentUser != null;
        }

        public bool IsCurrentUserAdmin()
        {
            return App.CurrentUser?.Role == "Admin";
        }

        public User GetCurrentUser()
        {
            return App.CurrentUser;
        }


    }
}
