using Best_Practices.Models;
using System;
using System.Collections.Generic;

namespace Best_Practices.Repositories
{
    public interface IVehicleRepository
    {
        // Las lecturas son copias. Find devuelve null si el ID no existe.
        ICollection<Vehicle> GetVehicles();
        Vehicle Find(Guid id);
        void AddVehicle(Vehicle vehicle);

        // Una actualización también puede fallar si otra solicitud guardó cambios.
        bool Update(Vehicle vehicle);
        bool Delete(Guid id);
    }
}
