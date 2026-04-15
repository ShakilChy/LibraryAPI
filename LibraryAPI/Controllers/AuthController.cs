using LibraryAPI.Models;
using LibraryAPI.Repositories.RepoInterfaces;
using LibraryAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly IAuthRepository _repo;

        public AuthController(AuthService authService, IAuthRepository repo)
        {
            _authService = authService;
            _repo = repo;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var token = await _authService.Login(
                request.Email,
                request.Password
            );

            if (token == null)
                return Unauthorized("Invalid email or password");

            return Ok(new
            {
                token = token
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(User user)
        {
            await _repo.RegisterUser(user);

            return Ok("User registered successfully");
        }
    }
}
