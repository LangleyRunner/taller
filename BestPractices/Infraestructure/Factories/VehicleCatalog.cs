using System;
using System.Collections.Generic;
using System.Linq;

namespace Best_Practices.Infraestructure.Factories
{
    public sealed class VehicleCatalog
    {
        private readonly Dictionary<string, Creator> _creators;
        public IEnumerable<string> Keys => _creators.Keys;

        public VehicleCatalog(IEnumerable<Creator> creators)
        {
            // Detectar claves duplicadas al construir el catálogo evita altas ambiguas.
            _creators = creators.ToDictionary(c => c.Key, StringComparer.OrdinalIgnoreCase);
        }

        public Creator Find(string key)
            => key != null && _creators.TryGetValue(key, out var creator) ? creator : null;
    }
}
