using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkEasy.API.DTOs;
using ParkEasy.API.Services;

namespace ParkEasy.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ReservasController : ControllerBase
    {
        private readonly ReservaService _reservaService;
        
        public ReservasController(ReservaService reservaService)
        {
            _reservaService = reservaService;
        }
        
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ReservaCreateDto dto)
        {
            var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var reserva = await _reservaService.CreateReserva(usuarioId, dto);
            
            if (reserva == null)
                return BadRequest(new { message = "No hay plazas disponibles" });
            
            return Ok(reserva);
        }
        
        [HttpGet("mis-reservas")]
        public async Task<IActionResult> GetMisReservas()
        {
            var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var reservas = await _reservaService.GetReservasByUsuario(usuarioId);
            return Ok(reservas);
        }
    }
}