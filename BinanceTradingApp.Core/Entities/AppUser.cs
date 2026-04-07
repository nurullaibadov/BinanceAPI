using System;

namespace BinanceTradingApp.Core.Entities
{
    public class AppUser
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; } = "User";
        public string? BinanceApiKey { get; set; }
        public string? BinanceSecretKey { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
