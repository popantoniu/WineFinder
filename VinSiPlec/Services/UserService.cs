using VinSiPlec.Models;

namespace VinSiPlec.Services
{
    public class UserService
    {
        private readonly DatabaseService _database;

        public UserService(DatabaseService database)
        {
            _database = database;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            try
            {
                return await _database.GetUserAsync(); // <-- Must exist in DatabaseService
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve users: {ex.Message}");
            }
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            try
            {
                return await _database.GetUserByIdAsync(id); // <-- Must exist in DatabaseService
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve user: {ex.Message}");
            }
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            try
            {
                return await _database.GetUserByUsernameAsync(username); // <-- Must exist
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve user: {ex.Message}");
            }
        }

        public async Task<bool> UpdateUserRoleAsync(int userId, string newRole)
        {
            try
            {
                var user = await GetUserByIdAsync(userId);
                if (user == null)
                    return false;

                user.Role = newRole;
                return await _database.UpdateUserAsync(user); // <-- Must exist
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to update user role: {ex.Message}");
            }
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            try
            {
                var user = await GetUserByIdAsync(userId);
                if (user == null)
                    return false;

                return await _database.DeleteUserAsync(user); // <-- Must exist
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete user: {ex.Message}");
            }
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            try
            {
                return await _database.UpdateUserAsync(user); // <-- Must exist
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to update user: {ex.Message}");
            }
        }

        public async Task<List<User>> GetUsersByRoleAsync(string role)
        {
            try
            {
                return await _database.GetUsersByRoleAsync(role); // <-- Must exist
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve users by role: {ex.Message}");
            }
        }

        public async Task<int> GetUserCountAsync()
        {
            try
            {
                return await _database.GetUserCountAsync(); // <-- Must exist
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get user count: {ex.Message}");
            }
        }

        public async Task<int> GetAdminCountAsync()
        {
            try
            {
                return await _database.GetAdminCountByRoleAsync("Admin"); // <-- Must exist
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get admin count: {ex.Message}");
            }
        }
    }
}
