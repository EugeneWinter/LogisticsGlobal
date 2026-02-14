using Logistics.API.Data;
using Logistics.API.DTOs;
using Logistics.API.Models;
using Logistics.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Logistics.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            {
                return BadRequest("Пользователь с таким логином уже существует.");
            }

            var user = new User
            {
                Username = request.Username,
                FullName = request.FullName,
                PasswordHash = HashService.HashPassword(request.Password),
                Role = UserRole.Client
            };

            if (!await _context.Users.AnyAsync())
            {
                user.Role = UserRole.Admin;
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok("Регистрация успешна");
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
        {
            var hash = HashService.HashPassword(request.Password);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == request.Username && u.PasswordHash == hash);

            if (user == null)
            {
                return Unauthorized("Неверный логин или пароль");
            }

            return new AuthResponse
            {
                Id = user.Id,
                Username = user.Username,
                FullName = user.FullName,
                Role = user.Role.ToString()
            };
        }
    }
}