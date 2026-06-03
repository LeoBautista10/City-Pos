using System; 

namespace ITNS.ERP.Model
{
    public class Kpi_EDR_Log : CommonTableTrackingWithId
    {
        public Kpi_EDR_Log()
        { }

        public DateTime Date_MY { get; set; }
        public int CompanyId_FK { get; set; }
        public int War_WarehouseId_FK { get; set; }
        public int TypeEDR { get; set; } 
        public int? Sys_RetailTypeSaleId_FK { get; set; }
        public int? Cat_SubGroupId_FK { get; set; }
        public int? Cat_ThirdGroupId_FK { get; set; }
        public int? Cat_TypeInvoiceProviderId_FK { get; set; } 
        public decimal Total { get; set; }
        public decimal TotalAV { get; set; }
        public decimal TotalOC { get; set; }
        public decimal? Quantity { get; set; }

        public virtual Company Company { get; set; }
        public virtual Warehouse Branch { get; set; }
        public virtual RetailTypeSale RetailTypeSale { get; set; }
        public virtual SubGroup SubGroup { get; set; }
        public virtual ThirdGroup ThirdGroup { get; set; }
        public virtual TypeInvoiceProvider TypeInvoiceProvider { get; set; }
    }
}
