using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Quotation : CommonTableTrackingWithId
    {
        public Quotation()
        {
            this.QuotationProvider = new HashSet<QuotationProvider>();
            this.QuotationFile = new HashSet<QuotationFile>();
            this.PurchaseOrder = new HashSet<PurchaseOrder>();
        }

        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public string Name { get; set; }
        public int Sys_PurchaseStatusId_FK { get; set; }
        public int Cat_GroupId_FK { get; set; }
        public int Cat_CurrencyId_FK { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Observations { get; set; }
        public bool? Direct { get; set; }


        public virtual Company Company { get; set; }
        public virtual PurchaseStatus PurchaseStatus { get; set; }
        public virtual Group Group { get; set; }
        public virtual Currency Currency { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<QuotationProvider> QuotationProvider { get; set; }
        public virtual ICollection<QuotationFile> QuotationFile { get; set; }
        public virtual ICollection<RequisitionItem> RequisitionItem { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrder { get; set; }
    }
}