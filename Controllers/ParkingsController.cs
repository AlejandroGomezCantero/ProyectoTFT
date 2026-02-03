using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkEasy.API.DTOs;
using ParkEasy.API.Services;

namespace ParkEasy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParkingsController : ControllerBase
    {
        private readonly ParkingService _parkingService;
        
        public ParkingsController(ParkingService parkingService)
        {
            _parkingService = parkingService;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var parkings = await _parkingService.GetAllParkings();
            return Ok(parkings);
        }
        
        [HttpGet("cercanos")]
        public async Task<IActionResult> GetCercanos([FromQuery] double lat, [FromQuery] double lon)
        {
            var parkings = await _parkingService.GetParkingsCercanos(lat, lon);
            return Ok(parkings);
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var parking = await _parkingService.GetParkingById(id);
            
            if (parking == null)
                return NotFound();
            
            return Ok(parking);
        }
        
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ParkingCreateDto dto)
        {
            var parking = await _parkingService.CreateParking(dto);
            return CreatedAtAction(nameof(GetById), new { id = parking.Id }, parking);
        }
    }
}