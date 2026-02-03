using Microsoft.EntityFrameworkCore;
using ParkEasy.API.Models;

namespace ParkEasy.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Parking> Parkings { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Favorito> Favoritos { get; set; }
        public DbSet<Valoracion> Valoraciones { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configurar precisión de decimales
            modelBuilder.Entity<Parking>()
                .Property(p => p.PrecioPorHora)
                .HasPrecision(18, 2);
            
            modelBuilder.Entity<Reserva>()
                .Property(r => r.PrecioTotal)
                .HasPrecision(18, 2);
            
            // Relación Usuario-Reserva
            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Usuario)
                .WithMany(u => u.Reservas)
                .HasForeignKey(r => r.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // Relación Parking-Reserva
            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Parking)
                .WithMany(p => p.Reservas)
                .HasForeignKey(r => r.ParkingId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // Relación Usuario-Favorito
            modelBuilder.Entity<Favorito>()
                .HasOne(f => f.Usuario)
                .WithMany(u => u.Favoritos)
                .HasForeignKey(f => f.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // Índices únicos para evitar duplicados
            modelBuilder.Entity<Favorito>()
                .HasIndex(f => new { f.UsuarioId, f.ParkingId })
                .IsUnique();
            
            modelBuilder.Entity<Valoracion>()
                .HasIndex(v => new { v.UsuarioId, v.ParkingId })
                .IsUnique();
        }
    }
// }