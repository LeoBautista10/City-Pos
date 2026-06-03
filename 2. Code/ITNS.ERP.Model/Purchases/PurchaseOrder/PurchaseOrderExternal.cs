using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class PurchaseOrderExternal: CommonTableTrackingWithId
    {
        public PurchaseOrderExternal() 
        {
            this.PurchaseOrders = new HashSet<PurchaseOrder>();
            this.SummaryClosedContracts = new HashSet<SummaryClosedContracts>();
            this.PurchaseOrder = new HashSet<PurchaseOrder>();
        }
        public int Folio { get; set; }   
        public string FolioOriginal { get; set; }

        public string ContractDate { get; set; }
        public string BookingsTrafficDepartment { get; set; }
        public string PurchasescPrintSymb { get; set; }
        public string PurchaseIncotermCode { get; set; }
        public string DealCardLine { get; set; }
        public decimal CasesLoaded { get; set; }
        public decimal NetWeightLoaded { get; set; }
        public string NetWeightLoadedUnit { get; set; }
        public decimal PurchasePrice { get; set; }
        public string PurchasePriceUnit { get; set; }
        public decimal PurchaseQuantity { get; set; }
        public string PurchaseQuantityUnit { get; set; }
        public bool Used { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public bool Active { get; set; }
        public bool IsAuthorizedToClose { get; set; }
        public DateTime? Date_AuthorizedToClose { get; set; }
        public int? UserId_AuthorizedToClose { get; set; }
        public int? ExchangeCoverageId_FK { get; set; }
        public bool INC_PO { get; set; }
        public string CommentsReject_ClosePO { get; set; }
        public int? UserReject_ClosePO { get; set; }
        public DateTime? DateReject_ClosePO { get; set; }
        public int? Sys_StatusId_FK { get; set; }

        public virtual Company Company { get; set; }
        public virtual User User { get; set; }
        public virtual ExchangeCoverage ExchangeCoverage { get; set; }


        public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrder { get; set; }
        public virtual PurchaseStatus PurchaseStatus { get; set; }
        public virtual ICollection<SummaryClosedContracts> SummaryClosedContracts { get; set; }
        
    }
}
