using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PurchaseOrder : CommonTableTrackingWithId
    {
        public PurchaseOrder()
        {
            this.PurchaseOrderItem = new HashSet<PurchaseOrderItem>();
            this.PurchaseOrderFile = new HashSet<PurchaseOrderFile>();
            this.Reception = new HashSet<Reception>();
            this.PPInvoice = new HashSet<PPInvoice>();
            this.PPInvoiceOC = new HashSet<PPInvoiceOC>();
            this.PO_Children = new HashSet<PurchaseOrder>();
            this.WarehouseItem_Historical = new HashSet<WarehouseItem_Historical>();
            this.Logistic = new HashSet<Logistic>();
            this.Sale = new HashSet<Sale>();
            this.WarehousePOItem_Historical = new HashSet<WarehousePOItem_Historical>();
            this.PPInvoiceWAR = new HashSet<PPInvoiceWAR>();
            this.NextAction = new HashSet<NextAction>();
            this.Kpi_ExpensePO = new HashSet<Kpi_ExpensePO>();
            this.BankTransaction = new HashSet<BankTransaction>();
            this.Vales = new HashSet<Vales>();
            this.POConsignacionLog = new HashSet<POConsignacionLog>();
            this.PurchaseOrderTaxes = new HashSet<PurchaseOrderTaxes>();
        }


        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public DateTime RequiredDate { get; set; }
        public int Sys_PurchaseStatusId_FK { get; set; }
        public int Cat_ProviderId_FK { get; set; }
        public int Qtn_QuotationId_FK { get; set; }
        public int Cat_PaymentTermId_FK { get; set; }
        public int? WHS_WarehouseId_FK { get; set; }
        public bool OpenPurchaseOrder { get; set; }
        public decimal IVA { get; set; }
        public decimal TotalIVA { get; set; }
        public decimal Total { get; set; }
        public decimal ExchangeRate { get; set; }

        //public int? Cat_CustomAgentId_FK { get; set; }
        public int? Cat_Prodvider_CBId_FK { get; set; }//AGENTE ADUANAL
        public bool? ImportType { get; set; }
        public bool? IntegratedCost { get; set; }
        public bool? Received { get; set; }
        public bool DirectPurchase { get; set; }
        public bool ArticleService { get; set; }//articulo=true, servicio=false
        public int? Cat_IncotermId_FK { get; set; }
        public int? Cat_CityId_FK { get; set; }
        ///Datos rentencion
        public bool Retention { get; set; }
        public decimal? RetentionRate { get; set; }
        public decimal? RetentionAmount { get; set; }
        public int? Cat_ValueTaxesId_FK { get; set; }

        public bool PO_External { get; set; }
        public int? PurchaseOrderExternalId_FK { get; set; }
        public string  IncPO { get; set; }//campo que solicito lmx
        public bool PO_RelatedToAProject { get; set; }
        public int? PO_ParentId_FK { get; set; }

        public int? PO_PurchaseOrderExternalINCId_FK { get; set; }
        public decimal? EstimatedProfit { get; set; }
        public bool IsThisPurchaseOnConsignment { get; set; }

        #region Logistic
        public bool ETD_W { get; set; }
        public DateTime? ETD_S { get; set; }
        public DateTime? ETD_E { get; set; }
        public bool ETA_W { get; set; }
        public DateTime? ETA_S { get; set; }
        public DateTime? ETA_E { get; set; }
        #endregion
        public int? Cat_TypeInvoiceId_FK { get; set; }

        #region LABONITA
        public bool IsManifiesto { get; set; }
        #endregion

        public int? Cat_ProviderReciveFromId_FK { get; set; }
        public int? Cat_Region_DestinationId { get; set; }
        public string Reference { get; set; }
        public virtual RegionDestination RegionDestination { get; set; }  
        public virtual Company Company { get; set; }
        public virtual ProviderReciveFrom ProviderReciveFrom { get; set; }
        public virtual PurchaseStatus PurchaseStatus { get; set; }
        public virtual Provider Provider { get; set; }
        public virtual Quotation Quotation { get; set; }
        public virtual PaymentTerms PaymentTerms { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        public virtual User User { get; set; }
        public virtual ValueTaxes ValueTaxes { get; set; }
        public virtual PurchaseOrder PO_Parent { get; set; }
        public virtual Provider Provider_CB { get; set; }
        public virtual Incoterm Incoterm { get; set; }
        public virtual City City { get; set; }
        public virtual TypeInvoiceProvider TypeInvoiceProvider { get; set; }
        public virtual ICollection<PurchaseOrderItem> PurchaseOrderItem { get; set; }
        public virtual ICollection<PurchaseOrderHistorical> PurchaseOrderHistorical { get; set; }
        public virtual ICollection<PurchaseOrderFile> PurchaseOrderFile { get; set; }
        public virtual ICollection<Reception> Reception { get; set; }
        public virtual ICollection<PPInvoice> PPInvoice { get; set; }
        public virtual ICollection<PPInvoiceOC> PPInvoiceOC { get; set; }
        public virtual PurchaseOrderExternal PurchaseOrderExternal { get; set; }
        public virtual  PurchaseOrderExternal PurchaseOrderExternal_INC { get; set; }
        public virtual ICollection<PurchaseOrder> PO_Children { get; set; }
        public virtual ICollection<Sale> Sale { get; set; }
        public virtual ICollection<WarehouseItem_Historical> WarehouseItem_Historical { get; set; }
        public virtual ICollection<Logistic> Logistic { get; set; }
        public virtual ICollection<WarehousePOItem_Historical> WarehousePOItem_Historical { get; set; }
        public virtual ICollection<PPInvoiceWAR> PPInvoiceWAR { get; set; }

        public virtual ICollection<NextAction> NextAction { get; set; }
        public virtual ICollection<Kpi_ExpensePO> Kpi_ExpensePO { get; set; }
        public virtual ICollection<BankTransaction> BankTransaction { get; set; }
        public virtual ICollection<Vales> Vales { get; set; }
        public virtual ICollection<POConsignacionLog> POConsignacionLog { get; set; }
        public  ICollection<PurchaseOrderTaxes> PurchaseOrderTaxes { get; set; }
    }
}