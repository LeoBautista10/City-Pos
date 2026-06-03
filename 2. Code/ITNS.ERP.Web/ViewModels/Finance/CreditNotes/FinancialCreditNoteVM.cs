using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Finance;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Finance.CreditNotes
{
    public class FinancialCreditNoteVM : IValidatableObject
    {
        public int Id { get; set; }
        public string Folio { get; set; }
        public string FolioAP { get; set; }
        public string User { get; set; }
        public DateTime Date { get; set; }
        public int? CompanyId { get; set; }
        public string Company { get; set; }
        public Company _Company { get; set; }
        public int? CurrencyId { get; set; }
        public string CurrencyCode { get; set; }
        public int? CreditNoteConceptId { get; set; }
        public int? CustomerId { get; set; }
        public Customer _Customer { get; set; }
        public string Customer { get; set; }
        public decimal? DiscountAmount { get; set; }
        public bool? Percentage { get; set; }
        public int Invoice { get; set; }
        public string Observations { get; set; }
        public List<NCInvoiceItemsVM> ItemsList { get; set; }
        public string JsonItems { get; set; }

        public int? InvoiceId { get; set; } 
        public string DateInvoice { get; set; }
        public decimal? AmountMoney { get; set; }
        public bool Foreign { get; set; }

        public decimal? AmountTotal { get; set; }
        public decimal? Balance { get; set; }
        public decimal? Currentamount { get; set; }
        public decimal? CashDiscount { get; set; }
        public decimal? DiscountRate { get; set; }
        public decimal? Equivalent { get; set; }
        public decimal? NewBalance { get; set; }
        public decimal? IVA { get; set; }
        public decimal? Imp { get; set; }
        public decimal? ExchangeRate { get; set; }
        
        public string WayToPay { get; set; }
        public string PaymentMethod { get; set; }
        public int? WayToPayId { get; set; }
        public int? PaymentMethodId { get; set; }
        public string SATTipoRelacion { get; set; }
        public string SATUsoCFDI { get; set; }
        public bool SendMailUser { get; set; }
        public bool SendMailCustomer { get; set; }
        public string FolioInvoice { get; set; }
        public List<SelectListItem> FolioInvoiceList { get; set; }
        public List<SelectListItem> FolioInvoiceOrList { get; set; }
        public string UUID { get; set; }
        public int StatusID { get; set; }
        public string Status { get; set; }
        public bool PaidOut { get; set; }
        public decimal? AmountMoneyUSD { get; set; }
        public decimal? AmountMoneyMNX { get; set; }
        public bool ZeroRate { get; set; }
        public bool CInitial { get; set; }

        public int? TaxId { get; set; }// se usa cuando la nota de credito de descuento es por cliente
        public bool? ApplyToProvision { get; set; } = false;//se usa para BON par aindicar queaplica a provisiones

        public bool InEnglish { get; set; }

        public FinancialCreditNoteVM(CFDI_Invoice invoice,  decimal CurrencyValue, decimal DiscountAmount, decimal IVA, bool Percentage, Currency USD)
        {

            this.CInitial = invoice.CFDI_InvoiceItem.Any(a => a.Article.Code == "CI_Invoice");
            this.InvoiceId = invoice.Id;
            this.FolioInvoice = string.Format("{0}{1}", invoice.Company.CompanyStartFolio.PrefixInvoice, invoice.Folio);  
            this.DateInvoice = string.Format("{0:yyyy-MM-dd}", invoice.Created_Date);
            this.Foreign = invoice.Customer.Foreign; 
            this.AmountMoney = decimal.Parse(string.Format("{0:0.0000}", ((invoice.ToPay * invoice.ExchangeRate) / CurrencyValue)));
            this.AmountTotal = decimal.Parse(string.Format("{0:0.0000}", ((invoice.ToPay * invoice.ExchangeRate) / CurrencyValue)));
            this.Balance = decimal.Parse(string.Format("{0:0.0000}", ((invoice.ToPay * invoice.ExchangeRate) / CurrencyValue)));
            this.DiscountRate = DiscountAmount;
            if (Percentage)
                this.Equivalent = decimal.Parse(string.Format("{0:0.0000}", ((this.AmountTotal.Value * DiscountAmount) / 100)));
            else
                this.Equivalent = decimal.Parse(string.Format("{0:0.0000}", DiscountAmount));


            this.NewBalance = decimal.Parse(string.Format("{0:0.0000}", ((invoice.ToPay * invoice.ExchangeRate) / CurrencyValue) - this.Equivalent));
            this.Observations = invoice.Observations;


            decimal USD_EX = 0;
            if (invoice.Cat_CurrencyId_FK == 2)
            {
                this.AmountMoneyUSD = invoice.Total;
                this.AmountMoneyMNX = (invoice.Total * invoice.ExchangeRate);
            }
            else
            {
                if (invoice.Company.CompanySystemAlteration.DefaultLanguaje== ITNS.ERP.Model.System.enums.Languages.en_us)
                {
                     USD_EX = 1;
                }
                else
                {
                     USD_EX = USD.ExchangeRateHistoric.Where(s => s.Created_Date.Date == invoice.Created_Date.Date).FirstOrDefault().ExchangeRate;
                }
                
                
                
                this.AmountMoneyMNX = invoice.Total;
                this.AmountMoneyUSD = (invoice.Total / USD_EX);
            }

            if (!invoice.Customer.Foreign && !invoice.ZeroRate)
                Imp = decimal.Round((decimal)(Equivalent * (IVA / 100)), 2);
            else
                Imp = 0;
            this.ApplyToProvision = invoice.ApplyToProvision;

        }

        public FinancialCreditNoteVM(CFDI_Invoice cN, Currency USD, Currency MNX, List<SelectListItem> FolioAP, List<SelectListItem> FolioOr)
        {
            
                this.CInitial = cN.CFDI_InvoiceItem.Any(a => a.Article.Code == "CI_Invoice");
                this.TaxId = cN.Cat_ValueTaxesId_FK;
                this.IVA = cN.IVA;
                this.Id = cN.Id;
                this.CompanyId = cN.Cat_CompanyId_FK;
                this.Company = cN.Company.Name;
                this.CustomerId = cN.Cat_CustomerId_FK;
                this.Customer = cN.Customer.Name;
                this.CurrencyId = cN.Cat_CurrencyId_FK;
                this.CreditNoteConceptId = cN.CAT_CreditNoteConceptId_FK;
                this.DiscountAmount = cN.SubTotal;
                this.Observations = cN.Observations;
                this.Folio = string.Format("{0}{1}", cN.Company.CompanyStartFolio.PrefixCreditNote, cN.Folio);
                this.Date = cN.Created_Date;
                this.User = cN.User.UserName;
                this.WayToPayId = cN.Cat_SAT_WayToPayId_FK;
                this.PaymentMethodId = cN.Cat_SAT_PaymentMethodId_FK;
                this.FolioInvoiceList = FolioAP;
                this.FolioInvoiceOrList = FolioOr;
                this.CurrencyCode = cN.Currency.Code;
                this.ExchangeRate = cN.ExchangeRate;
                this.UUID = cN.UUID;
                this.Status = cN.InvoiceStatus.Name;
                this.StatusID = cN.InvoiceStatusId_FK;
                decimal USD_EX = !USD.ExchangeRateHistoric.Any(s => s.Created_Date.Date == cN.Created_Date.Date)?1:USD.ExchangeRateHistoric.SingleOrDefault(s => s.Created_Date.Date == cN.Created_Date.Date).ExchangeRate;
              
                if (cN.Cat_CurrencyId_FK == 2)
                {
                    this.AmountMoneyUSD = cN.Total;
                    this.AmountMoneyMNX = (cN.Total * cN.ExchangeRate);
                }
                else
                {
                    this.AmountMoneyMNX = cN.Total;
                    this.AmountMoneyUSD = (cN.Total / USD_EX);
                }

                List<NCInvoiceItemsVM> list = new List<NCInvoiceItemsVM>();
                if (cN.CFDI_InvoiceItem != null)
                {
                    foreach (var item in cN.CFDI_InvoiceItem)
                        list.Add(new NCInvoiceItemsVM(item, USD, MNX));

                    this.ItemsList = list;
                    this.JsonItems = Json.Encode(this.ItemsList);
                }

                this.ApplyToProvision = cN.ApplyToProvision;

          

         
        }


        public FinancialCreditNoteVM(CFDI_Invoice cN, Currency USD )
        {
            
                this.CInitial = cN.CFDI_InvoiceItem.Any(a => a.Article.Code == "CI_Invoice");
                this.TaxId = cN.Cat_ValueTaxesId_FK;
                this.IVA = cN.IVA;
                this.Id = cN.Id;
                this.CompanyId = cN.Cat_CompanyId_FK;
                this.Company = cN.Company.Name;
                this.CustomerId = cN.Cat_CustomerId_FK;
                this.Customer = cN.Customer.Name;
                this.CurrencyId = cN.Cat_CurrencyId_FK;
                this.CreditNoteConceptId = cN.CAT_CreditNoteConceptId_FK;
                this.DiscountAmount = cN.SubTotal;
                this.Observations = cN.Observations;
                this.Folio = string.Format("{0}{1}", cN.Company.CompanyStartFolio.PrefixCreditNote, cN.Folio);
                this.Date = cN.Created_Date;
                this.User = cN.User.UserName;
                this.WayToPayId = cN.Cat_SAT_WayToPayId_FK;
                this.PaymentMethodId = cN.Cat_SAT_PaymentMethodId_FK;
                //this.FolioInvoiceList = FolioAP;
                //this.FolioInvoiceOrList = FolioOr;
                this.CurrencyCode = cN.Currency.Code;
                this.ExchangeRate = cN.ExchangeRate;
                this.UUID = cN.UUID;
                this.Status = cN.InvoiceStatus.Name;
                this.StatusID = cN.InvoiceStatusId_FK;
                decimal USD_EX = !USD.ExchangeRateHistoric.Any(s => s.Created_Date.Date == cN.Created_Date.Date) ? 1 : USD.ExchangeRateHistoric.SingleOrDefault(s => s.Created_Date.Date == cN.Created_Date.Date).ExchangeRate;

                if (cN.Cat_CurrencyId_FK == 2)
                {
                    this.AmountMoneyUSD = cN.Total;
                    this.AmountMoneyMNX = (cN.Total * cN.ExchangeRate);
                }
                else
                {
                    this.AmountMoneyMNX = cN.Total;
                    this.AmountMoneyUSD = (cN.Total / USD_EX);
                }

                List<NCInvoiceItemsVM> list = new List<NCInvoiceItemsVM>();
                if (cN.CFDI_InvoiceItem != null)
                {

                    


                    foreach(var item in cN.InvoiceRelationNC)
                        list.Add(new NCInvoiceItemsVM(item, USD));
                    

                    //foreach (var item in cN.CFDI_InvoiceItem)
                    //    list.Add(new NCInvoiceItemsVM(item, USD, MNX));

                    this.ItemsList = list;
                    this.JsonItems = Json.Encode(this.ItemsList);
                }

                this.ApplyToProvision = cN.ApplyToProvision;

         


        }

        public FinancialCreditNoteVM()
        {
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {

            var validator = new FinancialCreditNoteVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
     
}