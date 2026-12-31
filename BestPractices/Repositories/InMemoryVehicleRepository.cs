using Best_Practices.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Best_Practices.Repositories
{
    // Una instancia por aplicación. El estado se descarta al cerrar el proceso.
    public sealed class InMemoryVehicleRepository : IVehicleRepository
    {
        private readonly Dictionary<Guid, Vehicle> _items = new Dictionary<Guid, Vehicle>();
        private readonly object _gate = new object();
        private long _revision;

        public ICollection<Vehicle> GetVehicles()
        {
            lock (_gate)
                return _items.Values.Select(v => v.Copy()).ToList();
        }

        public Vehicle Find(Guid id)
        {
            lock (_gate)
                return _items.TryGetValue(id, out var vehicle) ? vehicle.Copy() : null;
        }

        public void AddVehicle(Vehicle vehicle)
        {
            lock (_gate)
            {
                if (_items.ContainsKey(vehicle.ID))
                    throw new InvalidOperationException("El vehículo ya está registrado.");
                Save(vehicle);
            }
        }

        public bool Update(Vehicle vehicle)
        {
            lock (_gate)
            {
                // Impedir que una copia desactualizada sobrescriba una carga de combustible.
                if (!_items.TryGetValue(vehicle.ID, out var stored)
                    || stored.Revision != vehicle.Revision)
                    return false;
                Save(vehicle);
                return true;
            }
        }

        private void Save(Vehicle vehicle)
        {
            vehicle.Revision = ++_revision;
            _items[vehicle.ID] = vehicle.Copy();
        }

        public bool Delete(Guid id)
        {
            lock (_gate)
                return _items.Remove(id);
        }
    }
}
