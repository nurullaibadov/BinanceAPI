using BinanceTradingApp.Application.DTOs;
using BinanceTradingApp.Application.Interfaces;
using BinanceTradingApp.Core.Entities;
using BinanceTradingApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BinanceTradingApp.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly string _secretKey = "senin_cok_gizli_anahtarin_buraya_yazilir_12345";

        public AuthService(AppDbContext context) { _context = context; }

        public async Task<string> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash)) return null;
            return GenerateToken(user.Username, user.Role);
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Username == dto.Username)) throw new Exception("Kullanıcı adı alınmış.");
            await _context.Users.AddAsync(new AppUser 
            { 
                Username = dto.Username, 
                Email = dto.Email, 
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password), 
                Role = "User" 
            });
            await _context.SaveChangesAsync();
        }

        public Task<string> GenerateToken(string username, string role)
        {
            var key = Encoding.ASCII.GetBytes(_secretKey);
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[] { new Claim(ClaimTypes.Name, username), new Claim(ClaimTypes.Role, role) }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            return Task.FromResult(tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor)));
        }
    }
}
