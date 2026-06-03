using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class BranchSalesWeb : CommonTableTrackingWithId
    {
        public int Cat_WarehouseId_FK { get; set; }
        public virtual Warehouse Warehouse { get; set;}
    }
}
