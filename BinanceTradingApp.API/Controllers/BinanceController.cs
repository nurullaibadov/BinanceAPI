using BinanceTradingApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BinanceTradingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BinanceController : ControllerBase
    {
        private readonly IBinanceService _binanceService;
        public BinanceController(IBinanceService binanceService) => _binanceService = binanceService;

        [HttpGet("balance")]
        public async Task<IActionResult> GetBalance()
        {
            // Örnek olarak ID 1 (Admin) için çalıştırıyoruz. Gerçek projede Token'dan ID çekilmeli.
            return Ok(await _binanceService.GetAccountBalanceAsync(1));
        }
    }
}
