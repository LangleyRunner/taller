using Best_Practices.Infraestructure.Factories;
using Best_Practices.Models;
using Best_Practices.Repositories;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Diagnostics;

namespace Best_Practices.Controllers
{
    // Todos los formularios que modifican estado requieren un token válido.
    [AutoValidateAntiforgeryToken]
    public class HomeController : Controller
    {
        private readonly IVehicleRepository _repository;
        private readonly VehicleCatalog _catalog;

        public HomeController(IVehicleRepository repository, VehicleCatalog catalog)
        {
            _repository = repository;
            _catalog = catalog;
        }

        [HttpGet]
        public IActionResult Index()
        {
            // El listado y las altas siempre usan el mismo origen de datos.
            return View(new HomeViewModel
            {
                Vehicles = _repository.GetVehicles(),
                Models = _catalog.Keys
            });
        }

        [HttpPost]
        public IActionResult Add(string key)
        {
            var creator = _catalog.Find(key);
            if (creator == null)
                return Reject("Modelo desconocido.");

            _repository.AddVehicle(creator.Create());
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult StartEngine(string id) => Change(id, v => v.StartEngine());

        [HttpPost]
        public IActionResult StopEngine(string id) => Change(id, v => v.StopEngine());

        [HttpPost]
        public IActionResult AddGas(string id) => Change(id, v => v.AddGas());

        [HttpPost]
        public IActionResult Delete(string id)
        {
            if (!Guid.TryParse(id, out var vehicleId))
                return Reject("Identificador inválido.");
            if (!_repository.Delete(vehicleId))
                return Reject("Vehículo no encontrado.");
            return RedirectToAction(nameof(Index));
        }

        private IActionResult Change(string id, Action<Vehicle> operation)
        {
            if (!Guid.TryParse(id, out var vehicleId))
                return Reject("Identificador inválido.");

            var vehicle = _repository.Find(vehicleId);
            if (vehicle == null)
                return Reject("Vehículo no encontrado.");

            // Solo las reglas del vehículo generan mensajes destinados al usuario.
            try
            {
                operation(vehicle);
            }
            catch (InvalidOperationException rule)
            {
                return Reject(rule.Message);
            }

            if (!_repository.Update(vehicle))
                return Reject("El vehículo cambió o fue eliminado. Revisa la lista.");
            return RedirectToAction(nameof(Index));
        }

        private IActionResult Reject(string message)
        {
            // TempData conserva el aviso durante una redirección sin exponerlo en la URL.
            TempData["Error"] = message;
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
            => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
