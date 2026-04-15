using LibraryAPI.Models;

namespace LibraryAPI.Repositories.RepoInterfaces
{
    public interface IAuthRepository
    {
        Task<User> Login(string email);

        Task RegisterUser(User user);
    }
}
