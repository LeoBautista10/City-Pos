using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class PreInventoryProgram : CommonTableTrackingWithId
    {
        public PreInventoryProgram()
        {
            this.PreInventoryPorgram_Inventory = new HashSet<PreInventoryPorgram_Inventory>();
        }
        public int Folio { get; set; }
        
        public int WHS_WarehouseId_FK { get; set; }
        public int Week { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        
        public virtual ICollection<PreInventoryPorgram_Inventory> PreInventoryPorgram_Inventory { get; set; }


    }
}
