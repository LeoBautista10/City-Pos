using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class PreInventoryScheduleGroup2 : CommonTableTrackingWithId
    {
        public int Cat_PreInventoryScheduleId_Fk { get; set; }
        public int Cat_SubGroupId_Fk { get; set; }
        public virtual PreInventorySchedule PreInventorySchedule { get; set; }
        public virtual SubGroup Group2 { get; set; }
    }
}
