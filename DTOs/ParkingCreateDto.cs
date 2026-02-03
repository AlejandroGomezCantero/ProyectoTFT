using System.ComponentModel.DataAnnotations;

namespace ParkEasy.API.DTOs
{
    public class ParkingCreateDto
    {
        [Required]
        public string Nombre { get; set; } = string.Empty;
        
        [Required]
        public string Direccion { get; set; } = string.Empty;
        
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public decimal PrecioPorHora { get; set; }
        public int PlazasTotales { get; set; }
        public int PlazasDisponibles { get; set; }
        public string TipoVehiculo { get; set; } = "Coche";
        public string? Horarios { get; set; }
    }
}