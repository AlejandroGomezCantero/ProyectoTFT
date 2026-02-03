using Microsoft.EntityFrameworkCore;
using ParkEasy.API.Data;
using ParkEasy.API.DTOs;
using ParkEasy.API.Models;

namespace ParkEasy.API.Services
{
    public class ParkingService
    {
        private readonly AppDbContext _context;
        
        public ParkingService(AppDbContext context)
        {
            _context = context;
        }
        
        public async Task<List<Parking>> GetAllParkings()
        {
            return await _context.Parkings
                .Where(p => p.Activo)
                .Include(p => p.Valoraciones)
                .ToListAsync();
        }
        
        public async Task<List<Parking>> GetParkingsCercanos(double lat, double lon, double radioKm = 5)
        {
            // Fórmula Haversine simplificada (para distancias cortas)
            var parkings = await _context.Parkings
                .Where(p => p.Activo)
                .ToListAsync();
            
            return parkings.Where(p =>
            {
                var distancia = CalcularDistancia(lat, lon, p.Latitud, p.Longitud);
                return distancia <= radioKm;
            }).ToList();
        }
        
        public async Task<Parking?> GetParkingById(int id)
        {
            return await _context.Parkings
                .Include(p => p.Valoraciones)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        
        public async Task<Parking> CreateParking(ParkingCreateDto dto)
        {
            var parking = new Parking
            {
                Nombre = dto.Nombre,
                Direccion = dto.Direccion,
                Latitud = dto.Latitud,
                Longitud = dto.Longitud,
                PrecioPorHora = dto.PrecioPorHora,
                PlazasTotales = dto.PlazasTotales,
                PlazasDisponibles = dto.PlazasDisponibles,
                TipoVehiculo = dto.TipoVehiculo,
                Horarios = dto.Horarios
            };
            
            _context.Parkings.Add(parking);
            await _context.SaveChangesAsync();
            return parking;
        }
        
        private double CalcularDistancia(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371; // Radio de la Tierra en km
            var dLat = (lat2 - lat1) * Math.PI / 180;
            var dLon = (lon2 - lon1) * Math.PI / 180;
            
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }
    }
}