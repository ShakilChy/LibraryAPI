namespace LibraryAPI.Models
{
    public class BorrowTransaction
    {
        public int TransactionId { get; set; }

        public int BookId { get; set; }

        public int MemberId { get; set; }

        public DateTime BorrowDate { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
