using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Kpi_BranchExpense : CommonTableTrackingWithId
    {
        public Kpi_BranchExpense()
        { }

        public int Sys_TypeInvoiceProviderId_FK { get; set; } 
        public int War_WarehouseId_FK { get; set; }
        public decimal Expense_Amount { get; set; }
        public string Comment { get; set; }
        public DateTime Date_Expense { get; set; }

        public virtual Warehouse Branch { get; set; }
        public virtual TypeInvoiceProvider TypeInvoiceProvider { get; set; }
    }
}

