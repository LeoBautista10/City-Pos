using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class RequestQuotation :CommonTableTrackingWithId
    {
        public RequestQuotation()
        {
            this.RequestQuotationLog = new HashSet<RequestQuotationLog>();
            this.RQ_File = new HashSet<RequestQuotationFiles>();
            this.RQ_MaterialDataMaterial = new HashSet<RequestQuotationMaterialDataMaterial>();
            this.RQ_PurchasesItem = new HashSet<RequestQuotationPurchasesItems>();
            this.RQ_ProcessItem = new HashSet<RequestQuotationProcessItem>();
            this.SampleApplication = new HashSet<SampleApplication>();

            this.RequestQuotation_Children = new HashSet<RequestQuotation>();
        }

        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public string ProyectName { get; set; } 
        public string ProductName { get; set; } 
        public int Cat_CustumerId_FK { get; set; } 
        public string PartCustomer { get; set; } 
        public string Contact { get; set; } 
        public DateTime DateApplication { get; set; } 
        public int Sys_RequestQuotationStatusId_FK { get; set; }
        public decimal? SalePrice { get; set; }
        public string Product { get; set; }
        public bool Old { get; set; }

        public int? ParentId_Fk { get; set; }
        public int? Version { get; set; }


        public virtual Company Company { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual RequestQuotationStatus RequestQuotationStatus { get; set; }
        public virtual User User { get; set; }
        public virtual RequestQuotation RequestQuotation_Parent { get; set; }

        public virtual RequestQuotationMaterialData RequestQuotationMaterialData { get; set; }
        public virtual RequestQuotationPurchases RequestQuotationPurchase { get; set; }
        public virtual RequestQuotationEngineer RequestQuotationEngineer { get; set; }
        public virtual RequestQuotationProcess RequestQuotationProcess { get; set; }
        public virtual RequestQuotationProduction RequestQuotationProduction { get; set; }
        public virtual RequestQuotationPlanning RequestQuotationPlanning { get; set; }
        public virtual RequestQuotationQuoter RequestQuotationQuoter { get; set; }
        public virtual ICollection<RequestQuotationFiles> RQ_File { get; set; }
        public virtual ICollection<RequestQuotationLog> RequestQuotationLog { get; set; }
        public virtual ICollection<RequestQuotationMaterialDataMaterial> RQ_MaterialDataMaterial { get; set; }
        public virtual ICollection<RequestQuotationPurchasesItems> RQ_PurchasesItem { get; set; }
        public virtual ICollection<RequestQuotationProcessItem> RQ_ProcessItem { get; set; }
        public virtual ICollection<SampleApplication> SampleApplication { get; set; }

        public virtual ICollection<RequestQuotation> RequestQuotation_Children { get; set; }
    }
}
