using ParkEasy.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ParkEasy.API.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext context)
        {
            // Limpiar datos existentes (solo para desarrollo)
            context.Database.Migrate();

            // Si ya hay parkings, no hacer nada
            if (context.Parkings.Any())
            {
                return;
            }

            var parkings = new List<Parking>
            {
                // CENTRO HISTÓRICO
                new Parking
                {
                    Nombre = "Parking Plaza Nueva",
                    Direccion = "Plaza Nueva, s/n, 41001 Sevilla",
                    Latitud = 37.3886,
                    Longitud = -5.9953,
                    PrecioPorHora = 2.20m,
                    PlazasTotales = 250,
                    PlazasDisponibles = 45,
                    TipoVehiculo = "Coche",
                    Horarios = "24h",
                    Valoracion = 4.2,
                    Activo = true
                },
                new Parking
                {
                    Nombre = "Parking Catedral",
                    Direccion = "Av. de la Constitución, 41004 Sevilla",
                    Latitud = 37.3858,
                    Longitud = -5.9934,
                    PrecioPorHora = 2.50m,
                    PlazasTotales = 180,
                    PlazasDisponibles = 12,
                    TipoVehiculo = "Coche",
                    Horarios = "L-D: 7:00-23:00",
                    Valoracion = 4.5,
                    Activo = true
                },
                new Parking
                {
                    Nombre = "Parking Plaza de Armas",
                    Direccion = "Plaza de Armas, s/n, 41001 Sevilla",
                    Latitud = 37.3925,
                    Longitud = -6.0037,
                    PrecioPorHora = 1.80m,
                    PlazasTotales = 400,
                    PlazasDisponibles = 150,
                    TipoVehiculo = "Coche",
                    Horarios = "24h",
                    Valoracion = 4.0,
                    Activo = true
                },

                // TRIANA
                new Parking
                {
                    Nombre = "Parking Triana Centro",
                    Direccion = "Calle Páginas del Corro, 41010 Sevilla",
                    Latitud = 37.3836,
                    Longitud = -6.0025,
                    PrecioPorHora = 1.60m,
                    PlazasTotales = 120,
                    PlazasDisponibles = 35,
                    TipoVehiculo = "Coche",
                    Horarios = "24h",
                    Valoracion = 3.8,
                    Activo = true
                },
                new Parking
                {
                    Nombre = "Parking Puente de Triana",
                    Direccion = "Calle San Jacinto, 41010 Sevilla",
                    Latitud = 37.3865,
                    Longitud = -6.0042,
                    PrecioPorHora = 1.90m,
                    PlazasTotales = 90,
                    PlazasDisponibles = 20,
                    TipoVehiculo = "Coche",
                    Horarios = "L-D: 8:00-22:00",
                    Valoracion = 4.1,
                    Activo = true
                },

                // NERVIÓN
                new Parking
                {
                    Nombre = "Parking Nervión Plaza",
                    Direccion = "Calle Luis Montoto, 122, 41018 Sevilla",
                    Latitud = 37.3774,
                    Longitud = -5.9731,
                    PrecioPorHora = 1.50m,
                    PlazasTotales = 500,
                    PlazasDisponibles = 200,
                    TipoVehiculo = "Coche",
                    Horarios = "24h",
                    Valoracion = 4.3,
                    Activo = true
                },
                new Parking
                {
                    Nombre = "Parking Plaza de Cuba",
                    Direccion = "Plaza de Cuba, s/n, 41013 Sevilla",
                    Latitud = 37.3817,
                    Longitud = -5.9841,
                    PrecioPorHora = 1.40m,
                    PlazasTotales = 300,
                    PlazasDisponibles = 80,
                    TipoVehiculo = "Coche",
                    Horarios = "24h",
                    Valoracion = 3.9,
                    Activo = true
                },

                // ISLA DE LA CARTUJA
                new Parking
                {
                    Nombre = "Parking Isla Mágica",
                    Direccion = "Av. de los Descubrimientos, s/n, 41092 Sevilla",
                    Latitud = 37.4074,
                    Longitud = -6.0103,
                    PrecioPorHora = 3.00m,
                    PlazasTotales = 800,
                    PlazasDisponibles = 500,
                    TipoVehiculo = "Coche",
                    Horarios = "9:00-23:00",
                    Valoracion = 4.4,
                    Activo = true
                },
                new Parking
                {
                    Nombre = "Parking Estadio La Cartuja",
                    Direccion = "Av. de Andalucía, s/n, 41092 Sevilla",
                    Latitud = 37.4089,
                    Longitud = -6.0044,
                    PrecioPorHora = 2.00m,
                    PlazasTotales = 1000,
                    PlazasDisponibles = 750,
                    TipoVehiculo = "Coche",
                    Horarios = "Eventos deportivos",
                    Valoracion = 4.0,
                    Activo = true
                },

                // SANTA JUSTA
                new Parking
                {
                    Nombre = "Parking Estación Santa Justa",
                    Direccion = "Av. de Kansas City, s/n, 41007 Sevilla",
                    Latitud = 37.3918,
                    Longitud = -5.9745,
                    PrecioPorHora = 2.30m,
                    PlazasTotales = 600,
                    PlazasDisponibles = 100,
                    TipoVehiculo = "Coche",
                    Horarios = "24h",
                    Valoracion = 4.2,
                    Activo = true
                },

                // PARKINGS DE MOTOS
                new Parking
                {
                    Nombre = "Parking Motos Alameda",
                    Direccion = "Alameda de Hércules, 41002 Sevilla",
                    Latitud = 37.3977,
                    Longitud = -5.9934,
                    PrecioPorHora = 0.80m,
                    PlazasTotales = 50,
                    PlazasDisponibles = 15,
                    TipoVehiculo = "Moto",
                    Horarios = "24h",
                    Valoracion = 4.0,
                    Activo = true
                },
                new Parking
                {
                    Nombre = "Parking Motos Plaza España",
                    Direccion = "Av. de Isabel la Católica, 41004 Sevilla",
                    Latitud = 37.3768,
                    Longitud = -5.9866,
                    PrecioPorHora = 1.00m,
                    PlazasTotales = 80,
                    PlazasDisponibles = 30,
                    TipoVehiculo = "Moto",
                    Horarios = "24h",
                    Valoracion = 4.3,
                    Activo = true
                },

                // ZONA COMERCIAL
                new Parking
                {
                    Nombre = "Parking Los Arcos",
                    Direccion = "Av. de la Buhaira, s/n, 41018 Sevilla",
                    Latitud = 37.3693,
                    Longitud = -5.9698,
                    PrecioPorHora = 1.20m,
                    PlazasTotales = 700,
                    PlazasDisponibles = 250,
                    TipoVehiculo = "Coche",
                    Horarios = "L-D: 10:00-22:00",
                    Valoracion = 4.1,
                    Activo = true
                },
                new Parking
                {
                    Nombre = "Parking Torre Sevilla",
                    Direccion = "Calle Gonzalo Jiménez de Quesada, 2, 41092 Sevilla",
                    Latitud = 37.4034,
                    Longitud = -6.0007,
                    PrecioPorHora = 1.80m,
                    PlazasTotales = 350,
                    PlazasDisponibles = 100,
                    TipoVehiculo = "Coche",
                    Horarios = "24h",
                    Valoracion = 4.5,
                    Activo = true
                },

                // ZONA UNIVERSITARIA
                new Parking
                {
                    Nombre = "Parking Universidad de Sevilla - Reina Mercedes",
                    Direccion = "Av. Reina Mercedes, s/n, 41012 Sevilla",
                    Latitud = 37.3574,
                    Longitud = -5.9862,
                    PrecioPorHora = 1.00m,
                    PlazasTotales = 200,
                    PlazasDisponibles = 60,
                    TipoVehiculo = "Coche",
                    Horarios = "L-V: 7:00-21:00",
                    Valoracion = 3.7,
                    Activo = true
                }
            };

            context.Parkings.AddRange(parkings);
            context.SaveChanges();
        }
    }
}