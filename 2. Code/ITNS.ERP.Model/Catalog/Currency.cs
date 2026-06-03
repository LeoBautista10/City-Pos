using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Currency : CommonTableTrackingWithId
    {
        public Currency()
        {
            this.Provider = new HashSet<Provider>();
            this.Customer = new HashSet<Customer>();
            this.Sale = new HashSet<Sale>();
            this.Quotation = new HashSet<Quotation>();
            this.ArticlePrice = new HashSet<ArticlePrice>();
            this.ArticleProviderAgreement = new HashSet<ArticleProviderAgreement>();
            this.Bank = new HashSet<Bank>();
            this.PPInvoice = new HashSet<PPInvoice>();
            this.CFDI_Invoice = new HashSet<CFDI_Invoice>();
            this.ExchangeRateHistoric = new HashSet<ExchangeRateHistoric>();
            this.WinLostHistory = new HashSet<WinLostHistory>();
            this.SummaryClosedContracts = new HashSet<SummaryClosedContracts>();
            this.ExchangeCoverage = new HashSet<ExchangeCoverage>();
            this.Assets = new HashSet<Assets>();
            this.CXCCXPHistory = new HashSet<CXCCXPHistory>();
            this.WPPInvoice = new HashSet<PPInvoice>();
            this.CFDI_InvoiceTransferInformation_Goods = new HashSet<CFDI_InvoiceTransferInformation_Goods>();
            this.TravelExpenses = new HashSet<TravelExpenses>();
            this.SA_POSPaymentsMethod = new HashSet<SA_POSPaymentsMethod>();
            this.RetailPaymentMethod = new HashSet<RetailPaymentMethod>();
            this.CurrencyBill = new HashSet<CurrencyBill>();
            this.Trav_Invoice = new HashSet<Trav_Invoice>();
        }

        public string Code { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public decimal ExchangeRate { get; set; }


        public virtual ICollection<CurrencyBill> CurrencyBill { get; set; }
        public virtual ICollection<Provider> Provider { get; set; }
        public virtual ICollection<Customer> Customer { get; set; }
        public virtual ICollection<Sale> Sale { get; set; }
        public virtual ICollection<Quotation> Quotation { get; set; }
        public virtual ICollection<ArticlePrice> ArticlePrice { get; set; }
        public virtual ICollection<ArticleProviderAgreement> ArticleProviderAgreement { get; set; }
        public virtual ICollection<Bank> Bank { get; set; }
        public virtual ICollection<PPInvoice> PPInvoice { get; set; }
        public virtual ICollection<PPInvoice> WPPInvoice { get; set; }
        public virtual ICollection<CFDI_Invoice> CFDI_Invoice { get; set; }
        public virtual ICollection<ExchangeRateHistoric> ExchangeRateHistoric { get; set; }
        public virtual ICollection<WinLostHistory> WinLostHistory { get; set; }
        public virtual ICollection<SummaryClosedContracts> SummaryClosedContracts { get; set; }
        public virtual ICollection<ExchangeCoverage> ExchangeCoverage { get; set; }
        public virtual ICollection<Assets> Assets { get; set; }
        public virtual ICollection<CXCCXPHistory> CXCCXPHistory { get; set; }
        public virtual ICollection<CFDI_InvoiceTransferInformation_Goods> CFDI_InvoiceTransferInformation_Goods { get; set; }
        public virtual ICollection<TravelExpenses> TravelExpenses { get; set; }
        public virtual ICollection<SA_POSPaymentsMethod> SA_POSPaymentsMethod { get; set; }
        public virtual ICollection<RetailPaymentMethod> RetailPaymentMethod { get; set; }

        public virtual ICollection<Trav_Invoice> Trav_Invoice { get; set; }
    }
}
