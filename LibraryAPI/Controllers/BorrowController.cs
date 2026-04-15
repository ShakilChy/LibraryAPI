using LibraryAPI.Repositories.RepoInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Librarian")]
    public class BorrowController : ControllerBase
    {
        private readonly IBorrowRepository _repo;

        public BorrowController(IBorrowRepository repo)
        {
            _repo = repo;
        }

        [HttpPost("borrow")]
        public async Task<IActionResult> BorrowBook(
            int bookId,
            int memberId,
            DateTime dueDate)
        {
            await _repo.BorrowBook(bookId, memberId, dueDate);

            return Ok("Book borrowed successfully");
        }

        [HttpPost("return")]
        public async Task<IActionResult> ReturnBook(int transactionId)
        {
            await _repo.ReturnBook(transactionId);

            return Ok("Book returned successfully");
        }
    }
}
