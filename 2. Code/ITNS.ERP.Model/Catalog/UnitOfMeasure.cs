
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class UnitOfMeasure : CommonTableTrackingWithId
    {
        public UnitOfMeasure()
        {
            this.Article = new HashSet<Article>();
            this.Requisition_ManualArticle = new HashSet<Requisition_ManualArticle>();
            this.SaleItem = new HashSet<SaleItem>();
            this.Sale_ProjectGroupItem = new HashSet<Sale_ProjectConceptItem>();
            this.Warehouse_LotPallet = new HashSet<Warehouse_LotPallet>();
            this.PPInvoice = new HashSet<PPInvoice>();
            this.CFDI_InvoiceTransferInformation_Goods = new HashSet<CFDI_InvoiceTransferInformation_Goods>();
            this.CFDI_InvoiceTransferInformation = new HashSet<CFDI_InvoiceTransferInformation>();
        }

        public string Code { get; set; }
        public string Name { get; set; }
        public string CodeSat { get; set; }
        public string DescriptionSAT { get; set; }
        public bool Active { get; set; }
        

        public virtual ICollection<Article> Article { get; set; }
        public virtual ICollection<Requisition_ManualArticle> Requisition_ManualArticle { get; set; }
        public virtual ICollection<UnitOfMeasureConversion> UMC_Base_UnitOfMeasureConversion { get; set; }
        public virtual ICollection<UnitOfMeasureConversion> UMC_Convert_UnitOfMeasureConversion { get; set; }
        public virtual ICollection<SaleItem> SaleItem { get; set; }
        public virtual ICollection<Sale_ProjectConceptItem> Sale_ProjectGroupItem { get; set; }
        public virtual ICollection<RequestQuotationMaterialData> RQ_MaterialData { get; set; }
        public virtual ICollection<Warehouse_LotPallet> Warehouse_LotPallet { get; set; }
        public virtual ICollection<PPInvoice> PPInvoice { get; set; }
        public virtual ICollection<CFDI_InvoiceTransferInformation_Goods> CFDI_InvoiceTransferInformation_Goods { get; set; }
        public virtual ICollection<CFDI_InvoiceTransferInformation> CFDI_InvoiceTransferInformation { get; set; }




    }
}
