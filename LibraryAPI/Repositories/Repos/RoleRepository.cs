using LibraryAPI.Models;
using LibraryAPI.Repositories.RepoInterfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Repositories.Repos
{
    public class RoleRepository:IRoleRepository
    {
        private readonly LibraryDbContext _context;

        public RoleRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task AddRole(string roleName)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_AddRole @RoleName={0}",
                roleName
            );
        }
    }
}
