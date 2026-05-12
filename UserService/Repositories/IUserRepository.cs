using UserService.Models;

namespace UserService.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetUserByEmailAsync(string email);   // Get a user by email
        Task AddUserAsync(User user);                  // Add a new user
        Task<IEnumerable<User>> GetAllUsersAsync();   // Get all users
    }
}