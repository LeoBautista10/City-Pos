using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class BankTransactionBranch
    {
        public BankTransactionBranch()
        { }

        public int Bank_FileId_FK { get; set; }
        public int War_WarehouseId_FK { get; set; }
        public decimal Expense_Amount { get; set; }

        public virtual Warehouse Branch { get; set; }
        public virtual Bank_File Bank_File { get; set; }
    }
}
