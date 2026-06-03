using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class PettyCash_MgrExpenseReportItems:CommonTableTrackingWithId
    {
        public int PettyCash_MgrExpenseReportId_FK { get; set; }
        public int PettyCashRequestId_FK { get; set; }

        public virtual PettyCash_MgrExpenseReport PettyCashRequest_MgrExpenseReport { get; set; }
        public virtual PettyCashRequests PettyCashRequests { get; set; }
    }
}
