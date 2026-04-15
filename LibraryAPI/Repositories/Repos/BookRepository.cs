using LibraryAPI.Models;
using LibraryAPI.Repositories.RepoInterfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Repositories.Repos
{
    public class BookRepository:IBookRepository
    {
        private readonly LibraryDbContext _context;

        public BookRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<List<Book>> GetBooks()
        {
            return await _context.Books
                .FromSqlRaw("EXEC sp_GetBooks")
                .ToListAsync();
        }

        public async Task AddBook(Book book)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_AddBook @Title={0},@Author={1},@ISBN={2},@CategoryId={3},@PublishedYear={4},@TotalCopies={5}",
                book.Title,
                book.Author,
                book.ISBN,
                book.CategoryId,
                book.PublishedYear,
                book.TotalCopies
            );
        }
    }
}
