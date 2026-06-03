using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.Cost
{
    public class ReportConCPVM
    {
        public ReportConCPVM() { }
        public int Id { get; set; }
        public string Folio { get; set; }
        public string Currency { get; set; }
        public DateTime DateBank { get; set; }
        public DateTime LimitDate { get; set; }
        public decimal Withdraw { get; set; }
        public string Provider { get; set; }
        public int ProviderId { get; set; }
        public bool BlackList { get; set; }
        public double PaymentDays { get; set; }
        public double LimitDays { get; set; }
        public List<ReportConCPInvoiceVM> Invoice { get; set; }
        public ReportConCPVM(Model.BankTransaction bt)
        {
            this.Id = bt.Id;
            this.Folio = string.Format("{0}{1}  ", bt.Bank.Company.CompanyStartFolio.PrefixBankTran, bt.Folio.ToString("0000"));
            this.Currency = bt.Bank.Currency.Code;
            this.DateBank = bt.Date_Bank.Value;
            this.LimitDate = new DateTime(this.DateBank.Year, this.DateBank.Month, 5).AddMonths(1);
            this.Withdraw = bt.Withdraw * -1;
            this.Invoice = new List<ReportConCPInvoiceVM>();
            this.LimitDays = Math.Ceiling((DateTime.Now - LimitDate ).TotalDays);
            this.PaymentDays = Math.Ceiling(( DateTime.Now - DateBank).TotalDays); 
            foreach (var p in bt.PPTransactionInvoice)
            {
                this.BlackList = p.PPInvoice.Provider.BlackList;
                this.Provider = p.PPInvoice.Provider.Name;
                this.ProviderId = p.PPInvoice.Cat_ProviderId_FK;
                this.Invoice.Add(new ReportConCPInvoiceVM(p.PPInvoice));
            }
        }
    }


    public class ReportConCPInvoiceVM
    {
        public string FolioInvoice { get; set; }
        public string UUID { get; set; }
        public string WayToPay { get; set; }
        public string PaymentMethod { get; set; }
        public bool Complement { get; set; }
        public string ComplementFolio { get; set; }
        public string ComplementUUID { get; set; }
        public string Provider { get; set; }
        public int ProviderId { get; set; }
        public bool Third_Parties { get; set; }
        public ReportConCPInvoiceVM() { }
        public ReportConCPInvoiceVM(Model.PPInvoice p)
        {
            this.ProviderId = p.Cat_ProviderId_FK;
            this.FolioInvoice = p.InvoiceFolio;
            this.UUID = p.UUID;
            this.WayToPay = p.SAT_WayToPay; 
            this.PaymentMethod = p.SAT_PaymentMethod;
            this.Complement = p.CPINV_PPInvoice.Where(w=> w.CP_PPInvoice.PP_InvoiceStatusID_FK!=9).Any();
            this.Third_Parties = p.Third_Parties;
            if (this.Complement)
            {
                this.ComplementFolio = p.CPINV_PPInvoice.Where(w => w.CP_PPInvoice.PP_InvoiceStatusID_FK != 9).FirstOrDefault().CP_PPInvoice.InvoiceFolio;
                this.ComplementUUID = p.CPINV_PPInvoice.Where(w => w.CP_PPInvoice.PP_InvoiceStatusID_FK != 9).FirstOrDefault().CP_PPInvoice.UUID;
            }
            this.Provider = p.ProviderName;
        }
    }
}