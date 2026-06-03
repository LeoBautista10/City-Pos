using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class PPInvoiceWAR : CommonTableTrackingWithId
    {
        public PPInvoiceWAR()
        { }
         
        public int PP_CN_InvoiceId_FK { get; set; }
        public int PO_PurchaseOrderId_FK { get; set; }
        public int CaT_ArticleId_FK { get; set; }
        public decimal KG_Day { get; set; }
        public decimal Expense_Amount { get; set; }

        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual Article Article { get; set; }
        public virtual PPInvoice PPInvoice { get; set; }
    }
}
