using System.ComponentModel.DataAnnotations;

namespace ParkEasy.API.Models
{
    public class Favorito
    {
        [Key]
        public int Id { get; set; }
        
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
        
        public int ParkingId { get; set; }
        public Parking Parking { get; set; }
        
        public DateTime FechaAgregado { get; set; } = DateTime.UtcNow;
    }
}