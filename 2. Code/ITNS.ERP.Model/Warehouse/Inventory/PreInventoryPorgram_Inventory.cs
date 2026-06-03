using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class PreInventoryPorgram_Inventory
    {
        public PreInventoryPorgram_Inventory() { }

        public int Id { get; set; }
        public int PreInventoryProgramId_Fk { get; set; }
        public int? InventoryId_Fk { get; set; }
        public int? PreInventory_ScheduleId_Fk { get; set; }
        public bool IsClosed { get; set; }
        public string Comment { get; set; }
        public virtual PreInventoryProgram PreInventoryProgram { get; set; }
        public virtual Inventory Inventory { get; set; }
        public virtual PreInventorySchedule PreInventorySchedule { get; set; }

    }
}
