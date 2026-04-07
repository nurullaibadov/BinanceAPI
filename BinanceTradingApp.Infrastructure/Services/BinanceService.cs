using BinanceTradingApp.Application.Interfaces;
using BinanceTradingApp.Core.Entities;
using BinanceTradingApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BinanceTradingApp.Infrastructure.Services
{
    public class BinanceService : IBinanceService
    {
        private readonly AppDbContext _context;
        private readonly HttpClient _httpClient;

        public BinanceService(AppDbContext context, HttpClient httpClient) { _context = context; _httpClient = httpClient; }

        public async Task<string> GetAccountBalanceAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null || string.IsNullOrEmpty(user.BinanceApiKey)) throw new Exception("API Key tanımlı değil.");

            string url = "https://api.binance.com/api/v3/account";
            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            
            // String interpolation yerine concatenation kullanıyorum
            string queryString = "timestamp=" + timestamp.ToString();
            string signature = CreateSignature(queryString, user.BinanceSecretKey);
            string fullUrl = url + "?" + queryString + "&signature=" + signature;

            using (var request = new HttpRequestMessage(HttpMethod.Get, fullUrl))
            {
                request.Headers.Add("X-MBX-APIKEY", user.BinanceApiKey);
                var response = await _httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode) return "Hata: " + response.StatusCode.ToString();
                return await response.Content.ReadAsStringAsync();
            }
        }

        private string CreateSignature(string message, string secret)
        {
            var keyBytes = Encoding.UTF8.GetBytes(secret);
            var messageBytes = Encoding.UTF8.GetBytes(message);
            using (var hmac = new HMACSHA256(keyBytes))
            {
                byte[] hash = hmac.ComputeHash(messageBytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
    }
}
