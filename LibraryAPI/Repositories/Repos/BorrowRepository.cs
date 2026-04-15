using LibraryAPI.Models;
using LibraryAPI.Repositories.RepoInterfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Repositories.Repos
{
    public class BorrowRepository:IBorrowRepository
    {
        private readonly LibraryDbContext _context;

        public BorrowRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task BorrowBook(int bookId, int memberId, DateTime dueDate)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_BorrowBook @BookId={0},@MemberId={1},@DueDate={2}",
                bookId,
                memberId,
                dueDate
            );
        }
        public async Task ReturnBook(int transactionId)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_ReturnBook @TransactionId={0}",
                transactionId
            );
        }
    }
}
