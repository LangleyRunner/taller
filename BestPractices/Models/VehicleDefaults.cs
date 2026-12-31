using System;

namespace Best_Practices.Models
{
    // Cada alta recibe sus propios valores. Aquí se añadirán las propiedades
    // comunes cuando negocio defina sus tipos y reglas.
    public sealed class VehicleDefaults
    {
        public int Year { get; }
        public decimal FuelLimit { get; }

        private VehicleDefaults(int year, decimal fuelLimit)
        {
            Year = year;
            FuelLimit = fuelLimit;
        }

        public static VehicleDefaults Current(DateTime date, decimal fuelLimit = 10m)
            => new VehicleDefaults(date.Year, fuelLimit);
    }
}
