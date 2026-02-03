using System.ComponentModel.DataAnnotations;

namespace ParkEasy.API.Models
{
    public class Parking
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string Nombre { get; set; }
        
        [Required]
        public string Direccion { get; set; }
        
        [Required]
        public double Latitud { get; set; }
        
        [Required]
        public double Longitud { get; set; }
        
        public decimal PrecioPorHora { get; set; }
        
        public int PlazasTotales { get; set; }
        
        public int PlazasDisponibles { get; set; }
        
        [MaxLength(50)]
        public string TipoVehiculo { get; set; } = "Coche"; // Coche, Moto, Furgoneta
        
        public string? Horarios { get; set; } // "24h" o "L-V: 8-22h"
        
        public double? Valoracion { get; set; } // Promedio de estrellas
        
        public bool Activo { get; set; } = true;
        
        // Relaciones
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
        public ICollection<Valoracion> Valoraciones { get; set; } = new List<Valoracion>();
    }
}