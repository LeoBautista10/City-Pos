using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class BoxCutItem : CommonTableTrackingWithId
    {
        public BoxCutItem() { }

        public int POS_BoxCutId_FK { get; set; }

        public int Cat_RetailPaymentMethodId_FK { get; set; }
        public decimal Total { get; set; }
        public decimal TotalSystem { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal Concilation { get; set; }
        public bool ItsConcilation { get; set; }

        public virtual RetailPaymentMethod RetailPaymentMethod { get; set; }
        public virtual BoxCut BoxCut { get; set; } 
    }
}
