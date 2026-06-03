using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Sale : CommonTableTrackingWithId
    {
        public Sale()
        {
            this.SaleItem = new HashSet<SaleItem>();
            this.Sale_ProjectConcept = new HashSet<Sale_ProjectConcept>();
            this.PickingList = new HashSet<PickingList>();
            this.Requisition = new HashSet<Requisition>();
            this.SaleChildren = new HashSet<Sale>();
            this.CFDI_Invoices = new HashSet<CFDI_Invoice>();
            this.SaleFiles = new HashSet<SaleFiles>();
            this.Logistic_DesOV = new HashSet<Logistic_DesOV>();
            this.Folios_SpareParts = new HashSet<Folios_SpareParts>(); 
        }

        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public DateTime CommitmentDate { get; set; }
        public int SA_StatusId_FK { get; set; }
        public int Sys_TypeSaleId_FK { get; set; }
        public int WHS_WarehouseId_FK { get; set; }
        public int Cat_CustomerId_FK { get; set; }
        public int Cat_CurrencyId_FK { get; set; }
        public DateTime DateExchangeRate { get; set; }
        public decimal ExchangeRate { get; set; }
        public int Cat_PaymentTermsId_FK { get; set; }
        public string PurchaseOrder { get; set; }
        public string PurchaseOrderFileName { get; set; }
        public int Cat_IncotermId_FK { get; set; }
        public int Cat_CustomerShipToId_FK { get; set; }
        public string Observations { get; set; }
        public string ObservationsForCustomer { get; set; }
        public bool? SoldOut { get; set; }
        public bool? Invoiced { get; set; }
        public bool SendMail { get; set; }
        public int? Authorized_Admin_UserId_FK { get; set; }
        public DateTime? Authorized_Date { get; set; }
        public string Authorized_Comments { get; set; }
        public int? Cancelled_Admin_UserId_FK { get; set; }
        public DateTime? Cancelled_Date { get; set; }
        public string Cancelled_Comments { get; set; }
        public decimal IVA { get; set; }
        public decimal? ProfitPercentage { get; set; }
        public string ResponsibleClient { get; set; }
        public bool? Close { get; set; }
        public bool? Retention { get; set; }
        public int? Cat_ValueTaxesId_FK { get; set; }
        public decimal? RetentionRate { get; set; }

        public bool SaleReference { get; set; }
        public int? SaleReferenceId_FK { get; set; }
        public bool ZeroRate { get; set; }
        public int? SellerId_FK { get; set; }
        public bool AutCreditLimit { get; set; }
        public bool OrderReference { get; set; }
        public int? PursherOrderId_FK { get; set; }
        public string ExtraData { get; set; }

        public string Reference { get; set; } //LFI

        #region Progrmacion de carga (logistica por camion)
        public DateTime? ProgramLoadDate { get; set; }
        public int? Cat_IdentificacionVehicularId_FK { get; set; }
        public int? PLUser { get; set; }
        public DateTime? PLDate { get; set; }
        #endregion

        public virtual IdentificacionVehicular IdentificacionVehicular { get; set; }
        public virtual Company Company { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual Sale_Status Sale_Status { get; set; }
        public virtual TypeSale TypeSale { get; set; }
        public virtual Currency Currency { get; set; }
        public virtual Incoterm Incoterm { get; set; }
        public virtual PaymentTerms PaymentTerms { get; set; }
        public virtual CustomerShipTo CustomerShipTo { get; set; }
        public virtual User User_Created_User { get; set; }
        public virtual User User_Authorized_User { get; set; }
        public virtual User User_Cancelled_User { get; set; }
        public virtual User User_Seller{ get; set; }
        public virtual User User_PrograminLoad { get; set; }
        public virtual ValueTaxes ValueTaxes { get; set; }
        public virtual PurchaseOrder PurchaseOrder_Ref { get; set; }
        public virtual ICollection<SaleItem> SaleItem { get; set; }
        public virtual ICollection<Sale_ProjectConcept> Sale_ProjectConcept { get; set; }
        public virtual  ICollection<PickingList> PickingList { get; set; }
        public virtual ICollection<Requisition> Requisition { get; set; }


        
        public virtual Sale SaleParent { get; set; }
        public virtual ICollection<Sale> SaleChildren { get; set; }
        public virtual ICollection<CFDI_Invoice>  CFDI_Invoices { get; set; }
        public virtual ICollection<SaleFiles> SaleFiles { get; set; }
        public virtual ICollection<Logistic_DesOV> Logistic_DesOV { get; set; }
        public virtual Sale_InvoiceTo Sale_InvoiceTo { get; set;}
        public virtual Sale_ManifiestoDiscount Sale_ManifiestoDiscount { get; set; }
        public virtual ICollection<Folios_SpareParts> Folios_SpareParts { get; set; }
    }
}