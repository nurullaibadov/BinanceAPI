using BinanceTradingApp.Application.DTOs;
using BinanceTradingApp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinanceTradingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService) => _authService = authService;

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var token = await _authService.LoginAsync(dto);
            return string.IsNullOrEmpty(token) ? Unauthorized("Hatalı giriş.") : Ok(new { Token = token });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try { await _authService.RegisterAsync(dto); return Ok("Kayıt başarılı."); }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpPost("forgot-password")]
        public IActionResult ForgotPassword([FromBody] string email) => Ok("Şifre sıfırlama linki " + email + " adresine gönderildi.");
    }
}
