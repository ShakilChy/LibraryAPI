namespace LibraryAPI.Repositories.RepoInterfaces
{
    public interface IBorrowRepository
    {
        Task BorrowBook(int bookId, int memberId, DateTime dueDate);

        Task ReturnBook(int transactionId);
    }
}
