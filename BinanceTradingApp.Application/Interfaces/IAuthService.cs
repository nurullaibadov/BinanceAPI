using BinanceTradingApp.Application.DTOs;
using System.Threading.Tasks;

namespace BinanceTradingApp.Application.Interfaces
{
    public interface IAuthService
    {
        Task<string> LoginAsync(LoginDto dto);
        Task RegisterAsync(RegisterDto dto);
        Task<string> GenerateToken(string username, string role);
    }
}
