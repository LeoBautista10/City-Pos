using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Finance.Cost
{
    public class CXCProfitAndLossVM
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int InvoiceId { get; set; }
        public string InvoiceFolio { get; set; }
        public string CurrencyCode { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal InvoiceExchangeRate { get; set; }
        public decimal AmountUSD { get; set; }
        public string PaymentFolio { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal BankExchangeRate { get; set; }
        public decimal InvoiceMXN { get; set; }
        public decimal PaymentMXN { get; set; }
        public decimal ProfitLoss { get; set; }
        public double DateDifference { get; set; }
        public int PaymentId { get; set; }

        public CXCProfitAndLossVM(CFDI_TransactionInvoice cf)
        {
            this.CustomerId = cf.Invoice.Cat_CustomerId_FK;
            this.CustomerName = string.Format("{0} | {1}", cf.Invoice.Customer.Code, cf.Invoice.Customer.Name);
            this.InvoiceId = cf.Invoice.Id;
            this.InvoiceFolio = string.Format("{0}{1}", cf.Invoice.Company.CompanyStartFolio.PrefixInvoice, cf.Invoice.Folio);
            this.InvoiceDate = cf.Invoice.Created_Date;
            this.InvoiceExchangeRate = cf.Invoice.ExchangeRate;
            this.AmountUSD = cf.Amount;

            this.PaymentId = cf.BankTransaction.Id;
            this.PaymentFolio = string.Format("{0}{1}", cf.Invoice.Company.CompanyStartFolio.PrefixBankTran, cf.BankTransaction.Folio);
            this.PaymentDate = cf.BankTransaction.Date_Bank.Value;
            this.BankExchangeRate = cf.BankTransaction.ExchangeRate.Value;

            this.CurrencyCode = cf.BankTransaction.Bank.Currency.Code;

            this.InvoiceMXN = AmountUSD * InvoiceExchangeRate;
            this.PaymentMXN = AmountUSD * BankExchangeRate;
            this.ProfitLoss = (AmountUSD * BankExchangeRate) - (AmountUSD * InvoiceExchangeRate);

            TimeSpan Difference = PaymentDate - InvoiceDate;
            this.DateDifference = Difference.TotalDays;
        }
        public CXCProfitAndLossVM(PPTransactionInvoice cf)
        {
            this.CustomerId = cf.PPInvoice.Cat_ProviderId_FK;
            this.CustomerName = string.Format("{0} | {1}", cf.PPInvoice.Provider.Code, cf.PPInvoice.Provider.Name);
            this.InvoiceId = cf.PPInvoice.Id;
            this.InvoiceFolio = string.Format("{0}{1}", cf.PPInvoice.Company.CompanyStartFolio.PrefixInvoice, cf.PPInvoice.InvoiceFolio);
            this.InvoiceDate = cf.PPInvoice.InvoiceDate.Value;
            this.InvoiceExchangeRate = cf.PPInvoice.Rate;
            this.AmountUSD = cf.PPInvoice.Amount;

            this.CurrencyCode = cf.PPInvoice.Currency.Code;

            this.PaymentId = cf.BankTransaction.Id;
            this.PaymentFolio = string.Format("{0}{1}", cf.PPInvoice.Company.CompanyStartFolio.PrefixBankTran, cf.BankTransaction.Folio);
            this.PaymentDate = cf.BankTransaction.Date_Bank.Value;
            this.BankExchangeRate = cf.BankTransaction.ExchangeRate.Value;

            this.InvoiceMXN = AmountUSD * InvoiceExchangeRate;
            this.PaymentMXN = AmountUSD * BankExchangeRate;
            this.ProfitLoss = (AmountUSD * InvoiceExchangeRate) - (AmountUSD * BankExchangeRate);

            TimeSpan Difference =  PaymentDate - InvoiceDate;
            this.DateDifference = Difference.TotalDays;
        }
         

        public CXCProfitAndLossVM() { }
    }
}