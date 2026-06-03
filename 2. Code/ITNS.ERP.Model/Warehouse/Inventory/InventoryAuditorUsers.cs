using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class InventoryAuditorUsers
    {
        public int Id { get; set; }
        public int InventoryId_FK{ get; set; }
        public int UserAuditorId_FK { get; set; }
        public DateTime Created_Date { get; set; }
        public int Created_User { get; set; }

        public virtual Inventory Inventory { get; set; }
        public virtual User User { get; set; }
    }
}
