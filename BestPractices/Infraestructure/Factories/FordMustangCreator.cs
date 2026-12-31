using Best_Practices.Models;
using System;

namespace Best_Practices.Infraestructure.Factories
{
    public sealed class FordMustangCreator : Creator
    {
        public FordMustangCreator(Func<DateTime> clock) : base(clock) { }

        public override string Key => "Mustang";

        public override Vehicle Create() => NewCar()
            .SetBrand("Ford")
            .SetModel(Key)
            .SetColor("Red")
            .Build();
    }
}
