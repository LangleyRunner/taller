using Best_Practices.Models;
using System;

namespace Best_Practices.Infraestructure.Factories
{
    public sealed class FordExplorerCreator : Creator
    {
        public FordExplorerCreator(Func<DateTime> clock) : base(clock) { }

        public override string Key => "Explorer";

        public override Vehicle Create() => NewCar()
            .SetBrand("Ford")
            .SetModel(Key)
            .SetColor("Black")
            .Build();
    }
}
