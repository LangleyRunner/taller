using System;

namespace Best_Practices.Models
{
    public class Motocycle : Vehicle
    {
        public override int Tires => 2;

        public Motocycle(string color, string brand, string model)
            : base(VehicleDefaults.Current(DateTime.Now, 5m), color, brand, model) { }
    }
}
