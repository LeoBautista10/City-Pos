

using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class CargoShip : CommonCat
    {
        public bool TypeTransport { get; set; }
        public virtual Company Company { get; set; }

        public CargoShip()
        {
            this.Logistic_C = new HashSet<Logistic>();
            this.Logistic_D = new HashSet<Logistic>();

        }

        public virtual ICollection<Logistic> Logistic_C { get; set; }
        public virtual ICollection<Logistic> Logistic_D { get; set; }
    }
}
