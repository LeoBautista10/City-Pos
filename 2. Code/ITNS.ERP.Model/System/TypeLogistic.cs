

using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class TypeLogistic : CommonTableTrackingWithId
    { 
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public int Day { get; set; }

        public TypeLogistic()

        {
            this.Logistic = new HashSet<Logistic>();
            this.ProviderLogistic = new HashSet<ProviderLogistic>();
        }
        public virtual ICollection<Logistic> Logistic { get; set; }
        public virtual ICollection<ProviderLogistic> ProviderLogistic { get; set; }
    }
}
