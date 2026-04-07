using System.Threading.Tasks;

namespace BinanceTradingApp.Application.Interfaces
{
    public interface IBinanceService
    {
        Task<string> GetAccountBalanceAsync(int userId);
    }
}
