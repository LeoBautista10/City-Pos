using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class UserInCharge:CommonTableTrackingWithId
    {
        public UserInCharge() { }
        public int UserParentId_FK { get; set; }
        public int UserChildId_Fk { get; set; }

        public virtual User UserParent { get; set; }
        public virtual User UserChild { get; set; }
    }
}
