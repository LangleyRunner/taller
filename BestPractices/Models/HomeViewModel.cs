using System.Collections.Generic;

namespace Best_Practices.Models
{
    public class HomeViewModel
    {
        public ICollection<Vehicle> Vehicles { get; set; }
        public IEnumerable<string> Models { get; set; }
    }
}
