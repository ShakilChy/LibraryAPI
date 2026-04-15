using LibraryAPI.Models;

namespace LibraryAPI.Repositories.RepoInterfaces
{
    public interface IBookRepository
    {
        Task<List<Book>> GetBooks();

        Task AddBook(Book book);
    }
}
