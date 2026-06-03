using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class PurchaseOrderTaxes:CommonTableTrackingWithId
    {
        public int PO_PurchaseOrderId_FK { get; set; }
        public int ValueTaxesId_FK { get; set; }
        public decimal ValueTax { get; set; }
        public bool Percentage { get; set; }
        public decimal Total { get; set; }//Importe

        public ValueTaxes ValueTaxes { get; set; }
        public PurchaseOrder PurchaseOrder { get; set; }
         
    }
}
