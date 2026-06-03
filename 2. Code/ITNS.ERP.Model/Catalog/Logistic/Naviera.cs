

using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Naviera : CommonCat
    {
        public virtual Company Company { get; set; }

        public Naviera()
        {
            this.Logistic = new HashSet<Logistic>(); 
        }
        public virtual ICollection<Logistic> Logistic { get; set; }
    }
}
