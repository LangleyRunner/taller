using Best_Practices.Models;
using System;

namespace Best_Practices.ModelBuilders
{
    public sealed class CarBuilder
    {
        private readonly Func<DateTime> _clock;
        private string _brand;
        private string _model;
        private string _color;

        public CarBuilder(Func<DateTime> clock) => _clock = clock;

        public CarBuilder SetBrand(string brand)
        {
            _brand = brand;
            return this;
        }

        public CarBuilder SetModel(string model)
        {
            _model = model;
            return this;
        }

        public CarBuilder SetColor(string color)
        {
            _color = color;
            return this;
        }

        public Car Build()
        {
            // Consultar el reloj en cada alta conserva el año histórico de los demás autos.
            var defaults = VehicleDefaults.Current(_clock());
            return new Car(defaults, _color, _brand, _model);
        }
    }
}
