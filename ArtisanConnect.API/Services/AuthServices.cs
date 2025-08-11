using ArtisanConnect.API.Data;
using ArtisanConnect.API.Models;
using ArtisanConnect.API.Helpers;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using ArtisanConnect.API.DTOs;

namespace ArtisanConnect.API.Services
{
    public class AuthService
    {
        private readonly AppDbContext _db;
        private readonly TokenService _tokenService;

        public AuthService(AppDbContext db, TokenService tokenService)
        {
            _db = db;
            _tokenService = tokenService;
        }

        public async Task<(bool Success, string Error)> RegisterAsync(RegisterDto request)
        {
            if (await _db.Users.AnyAsync(u => u.Email == request.Email))
                return (false, "Email already exists");

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                CreatedAt = DateTime.UtcNow,
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            //var token = _tokenService.GenerateJwt(user);
            return (true, null);
        }

        public async Task<(bool Success, string Token, string Error)> LoginAsync(string email, string password)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return (false, null, "Invalid credentials");

            var token = _tokenService.GenerateJwt(user);
            return (true, token, null);
        }
    }
}
