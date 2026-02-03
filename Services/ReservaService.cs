using Microsoft.EntityFrameworkCore;
using ParkEasy.API.Data;
using ParkEasy.API.DTOs;
using ParkEasy.API.Models;

namespace ParkEasy.API.Services
{
    public class ReservaService
    {
        private readonly AppDbContext _context;
        
        public ReservaService(AppDbContext context)
        {
            _context = context;
        }
        
        public async Task<Reserva?> CreateReserva(int usuarioId, ReservaCreateDto dto)
        {
            var parking = await _context.Parkings.FindAsync(dto.ParkingId);
            
            if (parking == null || parking.PlazasDisponibles <= 0)
                return null;
            
            var horas = (dto.FechaFin - dto.FechaInicio).TotalHours;
            var precioTotal = (decimal)horas * parking.PrecioPorHora;
            
            var reserva = new Reserva
            {
                UsuarioId = usuarioId,
                ParkingId = dto.ParkingId,
                FechaInicio = dto.FechaInicio,
                FechaFin = dto.FechaFin,
                PrecioTotal = precioTotal
            };
            
            parking.PlazasDisponibles--;
            
            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();
            
            return reserva;
        }
        
        public async Task<List<Reserva>> GetReservasByUsuario(int usuarioId)
        {
            return await _context.Reservas
                .Where(r => r.UsuarioId == usuarioId)
                .Include(r => r.Parking)
                .OrderByDescending(r => r.FechaCreacion)
                .ToListAsync();
        }
    }
}