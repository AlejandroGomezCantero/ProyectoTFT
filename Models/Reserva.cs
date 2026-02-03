using System.ComponentModel.DataAnnotations;

namespace ParkEasy.API.Models
{
    public class Reserva
    {
        [Key]
        public int Id { get; set; }
        
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
        
        public int ParkingId { get; set; }
        public Parking Parking { get; set; }
        
        public DateTime FechaInicio { get; set; }
        
        public DateTime FechaFin { get; set; }
        
        public decimal PrecioTotal { get; set; }
        
        [MaxLength(20)]
        public string Estado { get; set; } = "Activa"; // Activa, Completada, Cancelada
        
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
