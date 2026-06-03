using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SA_POSItemsLot:CommonTableTrackingWithId
    {
        public int SA_POSItemsId_FK { get; set; }
        public int WHS_LotItemId_FK { get; set; }
        public decimal Quantity { get; set; }
        public decimal SpecificCost { get; set; }

        public virtual SA_POSItems SA_POSItems { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem { get; set; }
    }
}
