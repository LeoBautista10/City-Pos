using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class ArqueoItem : CommonTableTrackingWithId
    {
        public ArqueoItem() { }

        public int POS_ArqueosId_FK { get; set; }

        public int Cat_RetailPaymentMethodId_FK { get; set; }
        public decimal Total { get; set; }
        public decimal TotalSystem { get; set; }
        public decimal ExchangeRate { get; set; }

        public virtual RetailPaymentMethod RetailPaymentMethod { get; set; }
        public virtual Arqueos Arqueos { get; set; }
    }
}
