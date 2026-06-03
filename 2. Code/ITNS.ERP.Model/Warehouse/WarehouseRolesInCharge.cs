using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class WarehouseRolesInCharge: CommonTableTrackingWithId
    {
        public int WHS_WarehouseId_FK { get; set; } 
        public int Sys_RoleId_FK { get; set; }

        public virtual Warehouse Warehouse { get; set; }
        public virtual Roles Roles { get; set; }

    }
}
