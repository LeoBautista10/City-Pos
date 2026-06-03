using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class TypeWarehouse : CommonTableTrackingWithId
    {
        public TypeWarehouse()
        {
            this.Warehouse = new HashSet<Warehouse>();
        }

        public string Code { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }


        public virtual ICollection<Warehouse> Warehouse { get; set; }
    }
}
