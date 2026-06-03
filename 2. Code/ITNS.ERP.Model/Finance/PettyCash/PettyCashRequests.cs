using ITNS.ERP.Model.System.enums.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class PettyCashRequests:CommonTableTrackingWithId
    {
        public PettyCashRequests() {

            this.PettyCashRequestsFolios = new HashSet<PettyCashRequestsFolios>();
            this.PettyCashRequest_ExpenseReport = new HashSet<PettyCashRequest_ExpenseReport>();
            this.PettyCashRequest_MgrExpenseReportItems = new HashSet<PettyCash_MgrExpenseReportItems>();
        }
        public int CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public int PettyCashId_FK { get; set; }
        public string RequestDescription { get; set; }
        public decimal AmountRequest { get; set; }
        public PettyCashRequestsStatus RequestsStatus { get; set; }

        public string CommentsAuthorization { get; set; }
        public string VoucherFileName { get; set; }
        public int? UserAuthorizationId_FK { get; set; }
        public DateTime? DateAuthorization { get; set; }

        public bool? ManagerExpenseCheck { get; set; }//este bitn se usa para el infrome de fgatos del manager de caja 


        public virtual Bank PettyCash { get; set; }
        public virtual Company Company { get; set; }
        public virtual User User { get; set; }
        public virtual User UserAutorization { get; set; }
        public virtual ICollection<PettyCashRequestsFolios> PettyCashRequestsFolios { get; set; }
        public virtual ICollection<PettyCashRequest_ExpenseReport> PettyCashRequest_ExpenseReport { get; set; }
        public virtual ICollection<PettyCash_MgrExpenseReportItems> PettyCashRequest_MgrExpenseReportItems { get; set; }
    }
}
