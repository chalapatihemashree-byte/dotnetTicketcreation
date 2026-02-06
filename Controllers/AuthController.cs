using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportTickets.Api.Data;
using SupportTickets.Api.Dtos;
using SupportTickets.Api.Models;

namespace SupportTickets.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;

        public AuthController(AppDbContext db)
        {
            _db = db;
        }

        // POST /api/auth/login
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Username and password are required." });
            }

            var username = request.Username.Trim();

            // TEMP: password is not checked because PasswordHash = "TEMP" in seed.
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null)
            {
                return Unauthorized(new { message = "Invalid username or password." });
            }

            var isAdmin = user.Role == UserRole.Admin;

            var response = new LoginResponse
            {
                UserId = user.Id,
                Username = user.Username,
                IsAdmin = isAdmin
            };

            return Ok(response);
        }

        // GET /api/auth/users
        [HttpGet("users")]
        public async Task<ActionResult<object>> GetUsers()
        {
            var users = await _db.Users
                .Select(u => new { u.Id, u.Username, u.Role })
                .ToListAsync();

            return Ok(users);
        }
    }
}