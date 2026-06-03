using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.Cost
{
    public class RepCXCInvVM
    {
        public RepCXCInvVM() { }

        public string ProviderName { get; set; }
        public string RFC { get; set; }
        public string Currency { get; set; }
        public string Folio { get; set; }
        public DateTime InvoceDate { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Iva16 { get; set; }
        public decimal Iva8 { get; set; }
        public decimal Iva4 { get; set; }
        public decimal Ret4 { get; set; }
        public decimal RetIVA10 { get; set; }
        public decimal Ret10 { get; set; }
        public decimal Ret125 { get; set; }
        public decimal TOTAL { get; set; }

        public string BKRef { get; set; }
        public string BKName { get; set; }
        public decimal PaidTotal { get; set; }
        public decimal ExchamgeRatePaid { get; set; }
        public DateTime? PaidDate { get; set; }
        public List<string> PO { get; set; }

        public int StatusID { get; set; }
        public string StatusName { get; set; }
        public string TypeInvoice { get; set; } 
        public bool ComplementF { get; set; }
        public bool CreditNote { get; set; }
        public bool Tax { get; set; }
        public bool Advance { get; set; }
        public bool Third_Parties { get; set; }

        public RepCXCInvVM(PPInvoice PP)
        {
            this.ProviderName = PP.Provider.Name;
            this.RFC = PP.ProviderRFC;
            this.Folio = PP.InvoiceFolio;
            this.Currency = PP.Currency.Code;
            this.InvoceDate = PP.InvoiceDate.Value; 
            this.ExchangeRate = PP.WinLostHistoryItem.Count() != 0 ? PP.WinLostHistoryItem.OrderByDescending(o => o.Created_Date).FirstOrDefault().ExchangeRate_OR : PP.Rate;

            this.Subtotal = PP.Amount - PP.PPTaxs.Where(s => s.IVA).Sum(s => s.Total) + PP.PPTaxs.Where(s => s.Retention).Sum(s => s.Total);
            this.TOTAL = PP.Amount;
            this.PO = new List<string>();
            if (PP.PPTaxs.Count() > 0)
            {
                if (PP.PPTaxs.Any(s => s.IVA && s.Tasa == (decimal)0.16 && s.TaxCodeSAT == "002"))
                    this.Iva16 = PP.PPTaxs.FirstOrDefault(s => s.IVA && s.Tasa == (decimal)0.16 && s.TaxCodeSAT == "002").Total;
                if (PP.PPTaxs.Any(s => s.IVA && s.Tasa == (decimal)0.08 && s.TaxCodeSAT == "002"))
                    this.Iva8 = PP.PPTaxs.FirstOrDefault(s => s.IVA && s.Tasa == (decimal)0.08 && s.TaxCodeSAT == "002").Total;
                if (PP.PPTaxs.Any(s => s.IVA && s.Tasa == (decimal)0.04 && s.TaxCodeSAT == "002"))
                    this.Iva4 = PP.PPTaxs.FirstOrDefault(s => s.IVA && s.Tasa == (decimal)0.04 && s.TaxCodeSAT == "002").Total;


                if (PP.PPTaxs.Any(s => s.Retention && s.Tasa == (decimal)0.04 && s.TaxCodeSAT == "002"))
                    this.Ret4 = PP.PPTaxs.FirstOrDefault(s => s.Retention && s.Tasa == (decimal)0.04 && s.TaxCodeSAT == "002").Total;
                if (PP.PPTaxs.Any(s => s.Retention && s.Tasa == (decimal)0.106666 && s.TaxCodeSAT == "002"))
                    this.RetIVA10 = PP.PPTaxs.FirstOrDefault(s => s.Retention && s.Tasa == (decimal)0.106666 && s.TaxCodeSAT == "002").Total;
                if (PP.PPTaxs.Any(s => s.Retention && s.Tasa == (decimal)0.10 && s.TaxCodeSAT == "001"))
                    this.Ret10 = PP.PPTaxs.FirstOrDefault(s => s.Retention && s.Tasa == (decimal)0.10 && s.TaxCodeSAT == "001").Total;
                if (PP.PPTaxs.Any(s => s.Retention && s.Tasa == (decimal)0.0125 && s.TaxCodeSAT == "001"))
                    this.Ret125 = PP.PPTaxs.FirstOrDefault(s => s.Retention && s.Tasa == (decimal)0.0125 && s.TaxCodeSAT == "001").Total;
            }
            if (PP.PPTransactionInvoice.Count() > 0)
            {
                foreach (var bk in PP.PPTransactionInvoice)
                {
                    this.BKRef = bk.BankTransaction.BankReferent;
                    this.BKName = bk.BankTransaction.Bank.Name;
                    this.PaidTotal = bk.BankTransaction.Withdraw>this.TOTAL? this.TOTAL * bk.ExchangeRate: bk.BankTransaction.Withdraw * bk.ExchangeRate;
                    this.ExchamgeRatePaid = bk.ExchangeRate;
                    this.PaidDate = bk.BankTransaction.Date_Bank;
                }
            }
            if (PP.PPInvoiceOC.Count() > 0)
            {
                foreach (var bk in PP.PPInvoiceOC)
                {
                    this.PO.Add(string.Format("{0}{1}", PP.Company.CompanyStartFolio.PrefixPurchaseOrder,bk.PurchaseOrder.Folio));
                }
            }

            this.StatusID = PP.PP_InvoiceStatusID_FK;
            this.TypeInvoice = PP.TypeInvoiceProvider == null ? "" : PP.TypeInvoiceProvider.Name;
            this.StatusName = PP.PPInvoiceStatus == null ? "" : PP.PPInvoiceStatus.Name;
            this.ComplementF = PP.Complement;
            this.CreditNote = PP.CreditNote;
            this.Tax = PP.Tax;
            this.Advance = PP.Advance;
            this.Third_Parties = PP.Third_Parties;

            if (PP.CreditNote)
            {
                this.Subtotal = this.Subtotal * -1;
                this.TOTAL = this.TOTAL * -1;
                if (PP.CN_PPInvoice.Count() != 0)
                    this.TypeInvoice = PP.CN_PPInvoice.FirstOrDefault().PPInvoice.TypeInvoiceProvider == null ? "" : PP.CN_PPInvoice.FirstOrDefault().PPInvoice.TypeInvoiceProvider.Name;
                else
                    this.TypeInvoice = "";
            }
        }
    }
}
