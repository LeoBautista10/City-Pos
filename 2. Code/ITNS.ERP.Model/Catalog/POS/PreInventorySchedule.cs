using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class PreInventorySchedule : CommonTableTrackingWithId
    {
        public PreInventorySchedule()
        {
            this.PreInventoryScheduleGroup2 = new HashSet<PreInventoryScheduleGroup2>();
            this.PreInventoryPorgram_Inventory = new HashSet<PreInventoryPorgram_Inventory>();
        }
        public int Cat_CompanyId_FK { get; set; }
        public DayOfWeek Day { get; set; }
        public int Cat_GroupId_Fk { get; set; }
        public int? Version { get; set; }
        public bool Active { get; set; }
        public virtual Group Group { get; set; }
        public virtual Company Company { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<PreInventoryScheduleGroup2> PreInventoryScheduleGroup2 { get; set; }

        public virtual ICollection<PreInventoryPorgram_Inventory> PreInventoryPorgram_Inventory { get; set; }

    }
}
