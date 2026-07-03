using UserService.Models;

namespace UserService.Interfaces
{
    public interface IUserRepository
    {

        Task<User> GetUserByIdAsync(Guid id);
        Task<User> GetUserByEmailAsync(string email);
        Task<IEnumerable<User>> GetAllUsersAsync();

        Task AddUserAsync(User user);

        Task DeleteUserByIdAsync(Guid id);

        Task UpdateUserByIdAsync(Guid id, User updatedUser);


    }
}
