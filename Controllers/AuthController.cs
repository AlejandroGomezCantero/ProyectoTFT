using Microsoft.AspNetCore.Mvc;
using ParkEasy.API.DTOs;
using ParkEasy.API.Services;

namespace ParkEasy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        
        public AuthController(AuthService authService)
        {
            _authService = authService;
        }
        
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var token = await _authService.Register(dto);
            
            if (token == null)
                return BadRequest(new { message = "El email ya está registrado" });
            
            return Ok(new { token });
        }
        
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var token = await _authService.Login(dto);
            
            if (token == null)
                return Unauthorized(new { message = "Credenciales inválidas" });
            
            return Ok(new { token });
        }
    }
}