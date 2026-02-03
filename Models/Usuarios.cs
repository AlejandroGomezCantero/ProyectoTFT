using System.ComponentModel.DataAnnotations;

namespace ParkEasy.API.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        public string PasswordHash { get; set; }
        
        [MaxLength(20)]
        public string? Telefono { get; set; }
        
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
        
        // Relaciones
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
        public ICollection<Favorito> Favoritos { get; set; } = new List<Favorito>();
    }
}