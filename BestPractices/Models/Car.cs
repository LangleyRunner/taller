namespace Best_Practices.Models
{
    public sealed class Car : Vehicle
    {
        public override int Tires => 4;

        public Car(VehicleDefaults defaults, string color, string brand, string model)
            : base(defaults, color, brand, model) { }
    }
}
