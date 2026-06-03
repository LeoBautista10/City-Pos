using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class NextAction : CommonTableTrackingWithId
    {  
        public string Description { get; set; } 

        public bool Completed { get; set; }
        public DateTime RequeridDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public int Assigned_UserID { get; set; }
        public int? PurchaseOrderId { get; set; } 
         
        public virtual User User { get; set; }
        public virtual PurchaseOrder PurchaseOrder { get; set; }

    }
}
