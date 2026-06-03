using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance
{
    public class ReportWL
    {
        public int Id { get; set; }
        public string Custumer { get; set; }
        public string Folio { get; set; }
        public string Observation { get; set; }
        public DateTime BillDate { get; set; }
        public string Currency { get; set; }
        public decimal Total { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal ExchangeRateToDay { get; set; }
        public decimal TotalMXN { get; set; }
        public decimal TotalMXNToDay { get; set; }
        public decimal Win { get; set; }
        public decimal Lost { get; set; }
        public decimal Diff { get; set; }
        public bool Foreign { get; set; }

        public ReportWL() { }

        public ReportWL(Model.CFDI_Invoice Pin, decimal C_ExchangeRate)
        {
            string Prefix = Pin.Cat_TypeInvoiceId_FK == 1 || Pin.Cat_TypeInvoiceId_FK == 4 || Pin.Cat_TypeInvoiceId_FK == 5 ?
                Pin.Company.CompanyStartFolio.PrefixInvoice : Pin.Company.CompanyStartFolio.PrefixCreditNote;

            this.Foreign = Pin.Customer.Foreign;
            this.Id = Pin.Id;
            this.Custumer = string.Format("{0} | {1}  ", Pin.Customer.Code, Pin.Customer.Name);
            this.Folio = string.Format("{0}{1}", Prefix, Pin.Folio.ToString("#####"));
            this.Observation = Pin.Observations;
            this.BillDate = Pin.Created_Date;
            this.Currency = Pin.Currency.Code;

            this.Total = Pin.Cat_TypeInvoiceId_FK == 2 || Pin.Cat_TypeInvoiceId_FK == 3 ? Pin.ToPay *-1: Pin.ToPay;
            this.ExchangeRate = Pin.ExchangeRate;
            this.ExchangeRateToDay = C_ExchangeRate;
            this.TotalMXN = Pin.ToPay * ExchangeRate;
            this.TotalMXNToDay = Pin.ToPay * ExchangeRateToDay;

            if (Pin.Cat_TypeInvoiceId_FK == 2 || Pin.Cat_TypeInvoiceId_FK == 3)
            {
                this.Diff =  TotalMXN- TotalMXNToDay;
                if (Diff > 0)
                    Win = Diff;
                else
                    Lost = Diff;
            }
            else
            {
                this.Diff = TotalMXNToDay - TotalMXN;
                if (Diff > 0)
                    Win = Diff;
                else
                    Lost = Diff;
            }

        }
         
        public ReportWL(Model.PPInvoice Pin, decimal C_ExchangeRate)
        {
            this.Id = Pin.Id;
            this.Custumer = string.Format("{0} | {1}  ", Pin.Provider.Code, Pin.Provider.Name);
            this.Folio = Pin.InvoiceFolio; 
            this.BillDate = Pin.InvoiceDate.Value;
            this.Currency = Pin.Currency.Code;
            this.Foreign = Pin.Provider.Foreign;
            this.Total = Pin.CreditNote? Pin.ToPay*-1: Pin.ToPay;
            this.ExchangeRate = Pin.Rate;
            this.ExchangeRateToDay = C_ExchangeRate;
            this.TotalMXN = Pin.ToPay * ExchangeRate;
            this.TotalMXNToDay = Pin.ToPay * ExchangeRateToDay;

            if (Pin.CreditNote)
            {

                this.Diff =TotalMXNToDay - TotalMXN ;
                if (Diff > 0)
                    Win = Diff;
                else
                    Lost = Diff;
            }
            else
            { 
                this.Diff = TotalMXN - TotalMXNToDay;
                if (Diff > 0)
                    Win = Diff;
                else
                    Lost = Diff;
            }

        }
         
        public ReportWL(Model.Bank Pin, decimal C_ExchangeRate, DateTime EndDate)
        {
            this.Id = Pin.Id;
            this.Custumer = Pin.Name; 
            this.Currency = Pin.Currency.Code;

            decimal Withdraw = Pin.BankTransaction.Where(s => s.Date_Bank.Value <= EndDate).Sum(s => s.Withdraw);
            decimal Deposit = Pin.BankTransaction.Where(s => s.Date_Bank.Value <= EndDate).Sum(s => s.Deposit);


            decimal WithdrawMXN = Pin.BankTransaction.Where(s => s.Date_Bank.Value <= EndDate).Sum(s => s.Withdraw * s.ExchangeRate.Value);
            decimal DepositMXN = Pin.BankTransaction.Where(s => s.Date_Bank.Value <= EndDate).Sum(s => s.Deposit * s.ExchangeRate.Value);

            this.Total = Deposit - Withdraw;
            this.TotalMXN = DepositMXN - WithdrawMXN;

            this.ExchangeRateToDay = C_ExchangeRate;  
            this.TotalMXNToDay = Total * ExchangeRateToDay;
            decimal diff =  TotalMXNToDay - TotalMXN;
            if (diff >= 0)
            {
                Win = diff;
            }
            else
            {
                Lost = diff;
            }
        }
    }
}