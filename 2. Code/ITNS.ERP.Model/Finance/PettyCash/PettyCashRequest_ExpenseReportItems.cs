using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class PettyCashRequest_ExpenseReportItems : CommonTableTrackingWithId
    {
        public PettyCashRequest_ExpenseReportItems()
        { 
        
        }
        
        public int PettyCashRequest_ExpenseReportId_FK { get; set; }
        public DateTime VoucherDate { get; set; }
        public string VoucherFile { get; set; }
        public int Cat_ExpenseTypeId_FK { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }


        
        public virtual ExpenseType ExpenseType { get; set; }
        public virtual PettyCashRequest_ExpenseReport PettyCashRequest_ExpenseReport { get; set; }
    }
}
