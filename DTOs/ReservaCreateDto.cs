using System.ComponentModel.DataAnnotations;

namespace ParkEasy.API.DTOs
{
    public class ReservaCreateDto
    {
        [Required]
        public int ParkingId { get; set; }
        
        [Required]
        public DateTime FechaInicio { get; set; }
        
        [Required]
        public DateTime FechaFin { get; set; }
    }
}