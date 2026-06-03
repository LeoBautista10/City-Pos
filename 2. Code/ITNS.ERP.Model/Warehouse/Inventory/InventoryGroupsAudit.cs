using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class AuditInventoryGroups
    {
        public int Id { get; set; }
        public int Inv_InventoryId_FK { get; set; }
        public int Cat_GroupId_FK { get; set; }


        public virtual Inventory Inventory { get; set; }
        public virtual Group Group { get; set; }

    }
}
