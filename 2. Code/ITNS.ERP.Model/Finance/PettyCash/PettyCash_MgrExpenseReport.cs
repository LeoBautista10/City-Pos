using ITNS.ERP.Model.System.enums.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class PettyCash_MgrExpenseReport:CommonTableTrackingWithId
    {

        public PettyCash_MgrExpenseReport()
        {
            this.PettyCashRequest_MgrExpenseReportItems = new HashSet<PettyCash_MgrExpenseReportItems>();
        }
        public int CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public int PettyCashId_FK { get; set; }
        public bool ReplenishmentMoney { get; set; }
        public bool? ReplenishmentCompleted { get; set; }
        
        public decimal Amount { get; set; }
        public string Comments { get; set; }
        public PettyCashRequestExpense_Status Status { get; set; }

        public int? UserAuthorizationId_Fk { get; set; }
        public string CommentsAuthorization { get; set; }
        public DateTime? DateAuthorization { get; set; }
        
        public virtual Bank Bank { get; set; }//petty cash
        public virtual Company Company { get; set; }
        public virtual User UserCreate { get; set; }
        public virtual User UserAuthorization { get; set; }
        public virtual ICollection<PettyCash_MgrExpenseReportItems> PettyCashRequest_MgrExpenseReportItems { get; set; }

    }
}
