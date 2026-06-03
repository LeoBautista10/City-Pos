using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Services.Notification.Entities
{
    class AdvanceNotification
    {
        [NotificationEmailField("TbBody")]
        public string TbBody { get; set; }

        [NotificationEmailField("StatusAdvanceName")]
        public string StatusAdvanceName { get; set; }

        [NotificationEmailField("FolioPayment")]
        public string FolioPayment { get; set; }

        [NotificationEmailField("DatePayment")]
        public string DatePayment { get; set; }

        [NotificationEmailField("Folio")]
        public string Folio { get; set; }

        [NotificationEmailField("ProviderName")]
        public string ProviderName { get; set; }

        [NotificationEmailField("DateInvoice")]
        public string DateInvoice { get; set; }

        [NotificationEmailField("POFolio")]
        public string POFolio { get; set; }

        [NotificationEmailField("CurrencyCode")]
        public string CurrencyCode { get; set; }

        [NotificationEmailField("Totaladv")]
        public string Totaladv { get; set; }

        [NotificationEmailField("ExchangeRate")]
        public string ExchangeRate { get; set; }

        [NotificationEmailField("Balance")]
        public string Balance { get; set; }
        public AdvanceNotification(PPInvoice PP)
        {
            this.StatusAdvanceName = PP.PPAdvanceStatus.Name;
            this.DatePayment = "";
            this.FolioPayment = "";
            this.Balance = "";
            foreach (var T in PP.PPTransactionInvoice.Where(w => w.Warranty == false))
            {
                this.DatePayment = T.BankTransaction.Date_Bank.Value.ToShortDateString();
                this.FolioPayment = string.Format("{0}{1}", PP.Company.CompanyStartFolio.PrefixBankTran, T.BankTransaction.Folio);
            }
            this.Folio = PP.InvoiceFolio;
            this.ProviderName = PP.ProviderName;
            this.DateInvoice = PP.InvoiceDate.Value.ToShortDateString();
            this.CurrencyCode = PP.Currency.Code;
            this.POFolio = PP.PPInvoiceOC.Count == 0 ? "" : PP.Company.CompanyStartFolio.PrefixPurchaseOrder + PP.PPInvoiceOC.FirstOrDefault().PurchaseOrder.Folio;
            this.Totaladv = string.Format("{0:c2}", PP.Amount);
            this.ExchangeRate = string.Format("{0:c2}", PP.Rate); 

            bool DevolutionAdvance = PP.PPTransactionDevolution.Any(a => a.Advance == true);
            decimal ADevolution= 0; 
            if (DevolutionAdvance)
            {
                ADevolution = PP.PPTransactionDevolution.Where(w => w.Advance == true).Sum(s=> s.BankTransaction.Deposit);
                
            }
            decimal Balance = PP.Amount - PP.PPInvoiceAdv_ADV.Sum(s => s.Amount * s.ExchangeRate);
            Balance -= (ADevolution);
            if (Balance < 0)
                this.Balance = string.Format("{0:c2}", 0);
            else
                this.Balance = string.Format("{0:c2}", Balance);

        }
    }
}
