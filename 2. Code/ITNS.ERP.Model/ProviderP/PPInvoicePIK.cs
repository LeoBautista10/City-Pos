using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
  public  class PPInvoicePIK
    {
        public PPInvoicePIK()
        { }

        public int PP_InvoiceId_FK { get; set; }
        public int PIK_PickingListId_FK { get; set; }
        public decimal Amount { get; set; }
        public decimal Expense_Amount { get; set; }

        public virtual PickingList PickingList { get; set; }
        public virtual PPInvoice PPInvoice { get; set; }
    }
}
