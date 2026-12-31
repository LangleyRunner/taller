using System;
using System.Linq;
using Best_Practices.Controllers;
using Best_Practices.Infraestructure.Factories;
using Best_Practices.Models;
using Best_Practices.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Pruebas
{
    // Pruebas ejecutables sin paquetes adicionales. Un fallo detiene la ejecución.
    internal static class Program
    {
        private static void Check(bool ok, string description)
        {
            if (!ok) throw new Exception(description);
            Console.WriteLine("OK " + description);
        }

        private static bool Rejected(Action operation)
        {
            try { operation(); }
            catch (InvalidOperationException) { return true; }
            return false;
        }

        private static void Main()
        {
            var date = new DateTime(2026, 12, 31);
            var factory = new FordEscapeCreator(() => date);
            var car = factory.Create();
            date = date.AddDays(1);
            Check(car.Year == 2026 && factory.Create().Year == 2027, "Cambio de año");
            Check(car.Brand == "Ford" && car.Model == "Escape" && car.Color == "Red", "Escape rojo");
            Check(Rejected(car.StartEngine), "Arranque sin combustible");
            for (int i = 0; i < 100; i++) car.AddGas();
            Check(Rejected(car.AddGas) && car.Gas == 10m, "Límite en la carga 101");
            car.StartEngine();
            Check(car.IsEngineOn() && Rejected(car.StartEngine), "Encendido y doble arranque");
            car.StopEngine();
            Check(!car.IsEngineOn(), "Apagado");

            var catalog = new VehicleCatalog(new Creator[] { factory });
            Check(catalog.Find("otro") == null, "Clave desconocida");
            var repo = new InMemoryVehicleRepository();
            CheckRepository(repo);
            repo.AddVehicle(car);
            var controller = new HomeController(repo, catalog);
            var view = (ViewResult)controller.Index();
            var model = (HomeViewModel)view.Model;
            Check(model.Vehicles.Single().ID == car.ID && model.Models.Single() == "Escape",
                "Index consulta el repositorio y el catálogo inyectados");
        }

        // El mismo contrato podrá probarse con un repositorio de base de datos vacío.
        private static void CheckRepository(IVehicleRepository repo)
        {
            var vehicle = new FordMustangCreator(() => DateTime.Now).Create();
            var id = vehicle.ID;
            repo.AddVehicle(vehicle);
            Check(Rejected(() => repo.AddVehicle(vehicle)), "ID duplicado");
            vehicle.AddGas();
            repo.GetVehicles().Single().AddGas();
            Check(repo.Find(id).Gas == 0m, "Aislamiento de las copias");
            var stale = repo.Find(id);
            Check(repo.Update(vehicle) && repo.Find(id).Gas == 0.1m, "Actualización explícita");
            Check(!repo.Update(stale), "Conflicto de versiones");
            Check(repo.Delete(id) && repo.Find(id) == null && !repo.Delete(id)
                && !repo.Update(vehicle), "Eliminación y ausencia");
        }
    }
}
