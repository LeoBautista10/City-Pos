using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.ledger
{
    public class LedgerGastos
    {
        public List<DT_Ledger> DT_Ledger { get; set; }
        public List<DT_OnlyOtherExpenses> DT_OnlyOtherExpenses { get; set; }

        public List<LedgerReportVM> DT_LedgerResume { get; set; }
    }
}
