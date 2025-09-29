using MyWebApi.Model;
using MyWebApi.Model.DTOs;


namespace MyWebApi.Interface.IService
{
    public interface IUserService
    {
        Task<User?> CreateUserAsync(UserDTO user);
        Task<User?> VerifyEmailAsync(string token);
        Task<User?> GetUserByIdAsync(int id);
        Task<string?> LoginAsync(LoginDTO loginDTO);
        Task<User?> GetUserByEmailAsync(string email);
        string GenerateJwtToken(User user);
    }
}