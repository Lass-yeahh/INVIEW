using InvenTracker.Data;
using InvenTracker.DTO;
using InvenTracker.Models;
using InvenTracker.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InvenTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(ApplicationDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(Register dto)
        {
            if (await _context.users.AnyAsync(u => u.Username == dto.Username))
                return BadRequest("Username already exists");

            var user = new User
            {
                Username = dto.Username.Trim(),
                PasswordHash = dto.Password.Trim(), 
                Role = dto.Role
            };

            _context.users.Add(user);
            await _context.SaveChangesAsync();
            return Ok("User registered successfully");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var username = dto.Username.Trim();
            var password = dto.Password.Trim();

            var user = await _context.users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null || user.PasswordHash != password)
                return Unauthorized("Invalid credentials");

            var token = _jwtService.GenerateToken(user);

            return Ok(new AuthResponseDto
            {
                Username = user.Username,
                Role = user.Role,
                Token = token
            });
        }
    }
}






        