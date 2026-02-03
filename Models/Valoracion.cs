using System.ComponentModel.DataAnnotations;

namespace ParkEasy.API.Models
{
    public class Valoracion
    {
        [Key]
        public int Id { get; set; }
        
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
        
        public int ParkingId { get; set; }
        public Parking Parking { get; set; }
        
        [Range(1, 5)]
        public int Estrellas { get; set; }
        
        [MaxLength(500)]
        public string? Comentario { get; set; }
        
        public DateTime FechaValoracion { get; set; } = DateTime.UtcNow;
    }
}