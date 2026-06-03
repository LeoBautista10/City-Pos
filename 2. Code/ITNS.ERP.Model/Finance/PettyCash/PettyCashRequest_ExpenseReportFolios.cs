using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class PettyCashRequest_ExpenseReportFolios : CommonTableTrackingWithId
    {
        public PettyCashRequest_ExpenseReportFolios() { }
        public int PettyCashRequest_ExpenseReportId_FK { get; set; }
        public int PettyCashRequest_FolioId_FK { get; set; }
        public decimal Percentage { get; set; }
        public decimal Amount { get; set; }

        public virtual PettyCashRequest_ExpenseReport PettyCashRequest_ExpenseReport { get; set; }
        public virtual PettyCashRequestsFolios PettyCashRequestsFolios { get; set; }
    }
}
