using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Transit : CommonTableTrackingWithId
    {
        public Transit()
        {
            this.PickingList = new HashSet<PickingList>();
        }
        public string Code { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public virtual ICollection<PickingList> PickingList { get; set; }
    }
}
