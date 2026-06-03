using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class SA_POSPayJoyAudit : CommonTableTrackingWithId
    {
        public int SA_POSId_FK { get; set; }
        public Model.System.enums.Sales.POS.PayJoyAuditoriaStatus Status { get; set; }
        public string Comment { get; set; }
        public virtual SA_POS SA_POS { get; set; }
        public virtual User User { get; set; }
    }
}
