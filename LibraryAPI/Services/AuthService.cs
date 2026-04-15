using LibraryAPI.Helpers;
using LibraryAPI.Repositories.RepoInterfaces;

namespace LibraryAPI.Services
{
    public class AuthService
    {
        private readonly IAuthRepository _repo;
        private readonly JwtTokenHelper _jwt;

        public AuthService(IAuthRepository repo, JwtTokenHelper jwt)
        {
            _repo = repo;
            _jwt = jwt;
        }

        public async Task<string> Login(string email, string password)
        {
            var user = await _repo.Login(email);

            if (user == null)
                return null;

            if (user.PasswordHash != password)
                return null;

            return _jwt.GenerateToken(user, user.RoleName);
        }
    }
}
