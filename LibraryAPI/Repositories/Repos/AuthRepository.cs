using LibraryAPI.Models;
using LibraryAPI.Repositories.RepoInterfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Repositories.Repos
{
    public class AuthRepository : IAuthRepository
    {
        private readonly LibraryDbContext _context;

        public AuthRepository(LibraryDbContext context)
        {
            _context = context;
        }
        public async Task<User> Login(string email)
        {
            return await _context.Users
                .FromSqlRaw("EXEC sp_LoginUser @Email={0}", email)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task RegisterUser(User user)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_RegisterUser @FullName={0},@Email={1},@PasswordHash={2},@RoleId={3}",
                user.FullName,
                user.Email,
                user.PasswordHash,
                user.RoleId
            );
        }
    }
}
