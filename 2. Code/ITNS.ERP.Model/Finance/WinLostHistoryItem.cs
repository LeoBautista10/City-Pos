using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class WinLostHistoryItem : CommonTableTrackingWithId
    {
        public WinLostHistoryItem()
        { 
        }

        public int WinLostHistoryId_FK { get; set; }
        public int? CFDI_InvoiceId_FK { get; set; }
        public int? PP_InvoiceId_FK { get; set; }
        public int? Cat_BankId_FK { get; set; }
        public decimal ExchangeRate_OR { get; set; }
        public decimal ExchangeRate_New { get; set; }
        public decimal Amount_USD { get; set; }
        public decimal Amount_MXN { get; set; }
        public decimal Amount_COM { get; set; }
        public decimal Amount_Dif { get; set; }

        public virtual WinLostHistory WinLostHistory { get; set; }
        public virtual CFDI_Invoice CFDI_Invoice { get; set; }
        public virtual PPInvoice PPInvoice { get; set; }
        public virtual Bank Bank { get; set; }
    }
}
