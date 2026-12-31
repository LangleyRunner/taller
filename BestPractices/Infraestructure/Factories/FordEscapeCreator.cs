using Best_Practices.Models;
using System;

namespace Best_Practices.Infraestructure.Factories
{
    public sealed class FordEscapeCreator : Creator
    {
        public FordEscapeCreator(Func<DateTime> clock) : base(clock) { }

        public override string Key => "Escape";

        public override Vehicle Create() => NewCar()
            .SetBrand("Ford")
            .SetModel(Key)
            .SetColor("Red")
            .Build();
    }
}
