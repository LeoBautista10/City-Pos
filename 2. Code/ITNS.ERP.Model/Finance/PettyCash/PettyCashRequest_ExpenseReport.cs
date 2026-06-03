using ITNS.ERP.Model.System.enums.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class PettyCashRequest_ExpenseReport : CommonTableTrackingWithId
    {
        public PettyCashRequest_ExpenseReport()
        {
            this.PettyCashRequest_ExpenseReportItems = new HashSet<PettyCashRequest_ExpenseReportItems>();
            this.PettyCashRequest_ExpenseReportFolios = new HashSet<PettyCashRequest_ExpenseReportFolios>();
        }
        public int Folio { get; set; }
        public string Description {get;set;}
        public int PettyCashRequestId_FK { get; set; }
        public PettyCashRequestExpense_Status Status { get; set; }
        public decimal TotalExpenseReport { get; set; }
        public int CompanyId_FK { get; set; }
        public int? User_AuthorizerId_FK { get; set; }
        public string CommentsAuthorization { get; set; }
        public DateTime? DateAuthorization { get; set; }

        public bool ReturnCash { get; set; }
        public decimal? AmountToBeReturned { get; set; }

        public virtual PettyCashRequests PettyCashRequests { get; set; }
        public virtual Company Company { get; set; }
        public virtual User User { get; set; }
        public virtual User UserAuthoization { get; set; }
        public virtual ICollection<PettyCashRequest_ExpenseReportItems> PettyCashRequest_ExpenseReportItems { get; set; }
        public virtual ICollection<PettyCashRequest_ExpenseReportFolios> PettyCashRequest_ExpenseReportFolios { get; set; }
    }
}
