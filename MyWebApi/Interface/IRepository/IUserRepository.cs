using MyWebApi.Model;
namespace MyWebApi.Interface.IRepository
{
    public interface IUserRepository
    {
        Task<User?> CreateUserAsync(User user);
        Task<User?> GetUserByIdAsync(int id);
        Task<User?> GetUserByVerificationTokenAsync(string token);
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByResetTokenAsync(string token);
        Task<User?> UpdateUserAsync(User user);
    }
}