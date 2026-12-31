using System;

namespace Best_Practices.Models
{
    public abstract class Vehicle : IVehicle
    {
        private bool _isEngineOn;
        public Guid ID { get; } = Guid.NewGuid();
        public abstract int Tires { get; }
        public string Brand { get; }
        public string Model { get; }
        public string Color { get; }
        public decimal Gas { get; private set; }
        public int Year => Defaults.Year;
        public decimal FuelLimit => Defaults.FuelLimit;
        protected VehicleDefaults Defaults { get; }
        internal long Revision { get; set; }

        protected Vehicle(VehicleDefaults defaults, string color, string brand, string model)
        {
            Defaults = defaults ?? throw new ArgumentNullException(nameof(defaults));
            if (string.IsNullOrWhiteSpace(brand) || string.IsNullOrWhiteSpace(model)
                || string.IsNullOrWhiteSpace(color))
                throw new ArgumentException("Indique marca, modelo y color.");
            Brand = brand.Trim();
            Model = model.Trim();
            Color = color.Trim();
        }

        // Los campos de referencia son inmutables. Si se añaden colecciones
        // mutables, habrá que copiarlas aquí para mantener aislado el repositorio.
        internal Vehicle Copy() => (Vehicle)MemberwiseClone();

        public void AddGas()
        {
            // Validar el resultado en décimas exactas evita sobrepasar el tanque.
            const decimal amount = 0.1m;
            if (Gas + amount > FuelLimit)
                throw new InvalidOperationException("El tanque está lleno.");
            Gas += amount;
        }

        public bool NeedsGas() => Gas <= 0m;
        public bool IsEngineOn() => _isEngineOn;

        public void StartEngine()
        {
            if (_isEngineOn)
                throw new InvalidOperationException("El motor ya está encendido.");
            if (NeedsGas())
                throw new InvalidOperationException("Agrega combustible antes de encender el motor.");
            _isEngineOn = true;
        }

        public void StopEngine()
        {
            if (!_isEngineOn)
                throw new InvalidOperationException("El motor ya está apagado.");
            _isEngineOn = false;
        }
    }
}
