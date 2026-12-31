using Best_Practices.Infraestructure.Factories;
using Best_Practices.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Best_Practices.Infraestructure.DependencyInjection
{
    public class ServicesConfiguration
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // Con el esquema listo, sustituir este registro por el repositorio
            // persistente con ciclo de vida por solicitud.
            services.AddSingleton<IVehicleRepository, InMemoryVehicleRepository>();
            services.AddSingleton<Func<DateTime>>(() => DateTime.Now);

            // Para ampliar el catálogo basta registrar otra subclase de Creator.
            services.AddSingleton<Creator, FordMustangCreator>();
            services.AddSingleton<Creator, FordExplorerCreator>();
            services.AddSingleton<Creator, FordEscapeCreator>();
            services.AddSingleton<VehicleCatalog>();
        }
    }
}
