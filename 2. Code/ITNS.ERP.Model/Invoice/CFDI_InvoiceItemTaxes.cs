using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class CFDI_InvoiceItemTaxes : CommonTableTrackingWithId
    {
        public CFDI_InvoiceItemTaxes()
        {  
        }

        public int CFDI_InvoiceItemId_FK { get; set; }
        public int ValueTaxesId_FK { get; set; } 
        public decimal Value { get; set; }
        public bool Percentage { get; set; }
        public decimal Total { get; set; }//Importe
        public bool Iva { get; set; }
        public decimal IvaValue { get; set; }
        public decimal IvaTotal { get; set; }
        

        public virtual ValueTaxes ValueTaxes { get; set; } 
        public virtual CFDI_InvoiceItem CFDI_InvoiceItem { get; set; }
    }
}
