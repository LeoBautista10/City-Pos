using System.Collections.Generic;
using System;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CFDI_Invoice : CommonTableTrackingWithId
    {
        public CFDI_Invoice()
        {
            this.CFDI_InvoiceItem = new HashSet<CFDI_InvoiceItem>();
            this.InvoiceRelationNC = new HashSet<CFDI_InvoiceRelation>();
            this.InvoiceRelationOR = new HashSet<CFDI_InvoiceRelation>();
            this.InvoiceRelationAP = new HashSet<CFDI_InvoiceRelation>();
            this.TransactionInvoice = new HashSet<CFDI_TransactionInvoice>();
            this.BankTransaction = new HashSet<BankTransaction>();
            this.WinLostHistoryItem = new HashSet<WinLostHistoryItem>();
            this.MonthlyClosureInvoices = new HashSet<MonthlyClosureInvoices>();
            this.CFDI_InvoiceChildren = new HashSet<CFDI_Invoice>();
            this.CFDI_InvoiceItem = new HashSet<CFDI_InvoiceItem>();
            this.CFDI_Manual = new HashSet<CFDI_Manual>();
            this.CXCCXPHistory = new HashSet<CXCCXPHistory>();
            this.SA_POSInvoice = new HashSet<SA_POSInvoice>();
            this.CurrentCfdiVersion = CurrentCfdiVersion;
            this.SA_POSPayJoyBalance = new HashSet<SA_POSPayJoyBalance>();
            this.SA_POSPJB_POCommission = new HashSet<SA_POSPayJoyBalance>();
            this.SA_POSPJB_PACommission = new HashSet<SA_POSPayJoyBalance>();
            this.MassTransferInvoiceTraslate = new HashSet<MassTransferInvoiceTraslate>();
            this.InvoiceInvoicesRelatedAP = new HashSet<CFDI_InvoiceInvoicesRelated>();
            this.InvoiceInvoicesRelatedOR = new HashSet<CFDI_InvoiceInvoicesRelated>();
            this.SA_POSLessPagoBalance = new HashSet<SA_POSLessPagoBalance>();
        }

        public int Folio { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal LastMonthExchangeRate { get; set; }
        public decimal Total { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Paid { get; set; }
        public decimal ToPay { get; set; }
        public string Observations { get; set; }
        public string PurchaseOrder { get; set; }
        public decimal IVA { get; set; }
        public string UUID { get; set; }

        public int InvoiceStatusId_FK { get; set; }
        public int Cat_CustomerId_FK { get; set; }
        public int? Cat_PaymentTermsId_FK { get; set; }
        public int? CAT_CreditNoteConceptId_FK { get; set; }
        public int? Cat_TypeInvoiceId_FK { get; set; }
        public int Cat_SAT_TypeRelationId_FK { get; set; }
        public int Cat_SAT_WayToPayId_FK { get; set; }
        public int Cat_SAT_PaymentMethodId_FK { get; set; }
        public int Cat_SAT_UseCFDIId_FK { get; set; }
        public int Cat_SAT_TypeDocumentId_FK { get; set; }
        public int Cat_CurrencyId_FK { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public int? Cat_CustomerShipToId_FK { get; set; }
        public int? Cat_LegentInvoiceId_FK { get; set; }
        public bool? StatusCancelPolicy { get; set; }
        public int? ParentId { get; set; }
        public bool Retention { get; set; }
        public decimal? RetentionRate { get; set; }
        public decimal? RetentionAmount { get; set; }
        public int? Cat_ValueTaxesId_FK { get; set; }

        /// <summary>
        /// Retencion Local
        /// </summary>
        public bool Retention_Local { get; set; }
        public decimal? RetentionRate_Local { get; set; }
        public decimal? RetentionAmount_Local { get; set; }
        public int? Cat_ValueTaxes_RL_Id_FK { get; set; }

        public int? SA_SaleReferenceId_FK { get; set; }
        public bool ZeroRate { get; set; }
        public bool ImmediateTaxCancellation { get; set; }
        public decimal? DiscountRate { get; set; }
        public decimal? DiscountAmount { get; set; }
        public bool? InvoiceTaxSummary { get; set; }
        public bool? FromPortalC { get; set; }
        public DateTime? StartDateForCreditDays { get; set; }
        public bool? ThisInvoiceHasAnyTransferInvoice { get; set; }
        public System.enums.CfdiVersion CurrentCfdiVersion { get;set; }
        public int?  WHS_WarehouseId_FK { get; set; }
        public bool? ApplyToProvision { get; set; }//Se usa para NC financiera en BON, posterior para reportes
        public int? Cat_SellerId_FK { get; set; }
        public string Reference { get; set; } // LFI

        public virtual User Seller { get; set; }
        public virtual PPInvoiceStatus InvoiceStatus { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual Company Company { get; set; }
        public virtual PaymentTerms PaymentTerms { get; set; }
        public virtual CreditNoteConcept CreditNoteConcept { get; set; }
        public virtual SAT_TypeRelation SAT_TypeRelation { get; set; }
        public virtual SAT_WayToPay SAT_WayToPay { get; set; }
        public virtual SAT_PaymentMethod SAT_PaymentMethod { get; set; }
        public virtual SAT_UseCFDI SAT_UseCFDI { get; set; }
        public virtual SAT_TypeDocument SAT_TypeDocument { get; set; }
        public virtual User User { get; set; }
        public virtual Currency Currency { get; set; }
        public virtual TypeInvoice TypeInvoice { get; set; }
        public virtual CustomerShipTo CustomerShipTo { get; set; }
        public virtual LegendInvoice LegendInvoice { get; set; }
        public virtual CFDI_Invoice ParentCFDI_Invoice { get; set; }
        public virtual ValueTaxes ValueTaxes { get; set; }
        public virtual ValueTaxes ValueTaxes_RL { get; set; }
        public virtual Sale Sale { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        
        public virtual ICollection<CFDI_InvoiceItem> CFDI_InvoiceItem { get; set; } 
        public virtual ICollection<CFDI_InvoiceRelation> InvoiceRelationNC { get; set; }
        public virtual ICollection<CFDI_InvoiceRelation> InvoiceRelationOR { get; set; }
        public virtual ICollection<CFDI_InvoiceRelation> InvoiceRelationAP { get; set; }
        public virtual ICollection<CFDI_TransactionInvoice> TransactionInvoice { get; set; }
        public virtual ICollection<BankTransaction> BankTransaction { get; set; }
        public virtual ICollection<WinLostHistoryItem> WinLostHistoryItem { get; set; }
        public virtual ICollection<MonthlyClosureInvoices> MonthlyClosureInvoices { get; set; }
        public virtual ICollection<CFDI_Invoice> CFDI_InvoiceChildren { get; set; }
        public virtual ICollection<PPFactoring> PPFactoring { get; set; }
        public virtual ICollection<CFDI_Manual> CFDI_Manual { get; set; }
        public virtual ICollection<CXCCXPHistory> CXCCXPHistory { get; set; }
       public virtual ICollection<SA_POSInvoice> SA_POSInvoice { get; set; }
        public virtual ICollection<SA_POSPayJoyBalance> SA_POSPayJoyBalance { get; set; }
        public virtual ICollection<SA_POSPayJoyBalance> SA_POSPJB_POCommission { get; set; }
        public virtual ICollection<SA_POSPayJoyBalance> SA_POSPJB_PACommission { get; set; }
        public virtual CFDI_InvoiceTransferInformation CFDI_InvoiceTransferInformation { get; set; }
        public virtual ICollection< MassTransferInvoiceTraslate> MassTransferInvoiceTraslate { get; set; }
        public virtual ICollection<CFDI_InvoiceInvoicesRelated> InvoiceInvoicesRelatedOR { get; set; }
        public virtual ICollection<CFDI_InvoiceInvoicesRelated> InvoiceInvoicesRelatedAP { get; set; }
        public ICollection<SA_POSLessPagoBalance> SA_POSLessPagoBalance { get; set; }

    }
}
