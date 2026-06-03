using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ObjectMaintenance : CommonTableTrackingWithId
    {
        public ObjectMaintenance()
        {
            this.Maintenance = new HashSet<Maintenance>();
        }

        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }


        public virtual ICollection<Maintenance> Maintenance { get; set; }
       
    }
}
