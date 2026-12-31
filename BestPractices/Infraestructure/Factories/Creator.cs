using Best_Practices.Models;
using Best_Practices.ModelBuilders;
using System;

namespace Best_Practices.Infraestructure.Factories
{
    public abstract class Creator
    {
        private readonly Func<DateTime> _clock;
        protected Creator(Func<DateTime> clock) => _clock = clock;

        // Cada creación usa un builder nuevo para aislar las solicitudes concurrentes.
        protected CarBuilder NewCar() => new CarBuilder(_clock);
        public abstract string Key { get; }
        public abstract Vehicle Create();
    }
}
