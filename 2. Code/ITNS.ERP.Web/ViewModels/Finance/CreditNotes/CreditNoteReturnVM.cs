using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Finance;
using ITNS.ERP.Web.ViewModels.Invoice;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Helpers;

namespace ITNS.ERP.Web.ViewModels.Finance.CreditNotes
{
    public class CreditNoteReturnVM : IValidatableObject
    {

        public int Id { get; set; }
        public string User { get; set; }
        public int Folio { get; set; }
        public string FolioCreditNotereturn { get; set; }
        public DateTime Date { get; set; }
        public int? CompanyId { get; set; }
        public string Company { get; set; }
        public int? CustomerId { get; set; }
        public string Customer { get; set; }
        public int? InvoiceId { get; set; }
        public string FolioInvoice { get; set; }
        public string FolioInvoiceAP { get; set; }
        public string DateInvoice { get; set; }
        public decimal? AmountMoney { get; set; }
        public decimal? AmountTotal { get; set; }
        public bool Foreign { get; set; }
        public string Observations { get; set; }
        public InvoiceVM InvoiceVM { get; set; }
        public string JsonInvoiceItem { get; set; }
        public List<CreditNoteReturnItemsVM> ListItems { get; set; }
        public string CreditNoteReturnItemsJson { get; set; }
        public List<CreditNoteReturnItemsVM> ListCN { get; set; }
        public Company _Company { get; set; }
        public Customer _Customer { get; set; }
        public string CurrencyCode { get; set; }
        public string Currency { get; set; }
        public int? CurrencyId { get; set; }
        public string WayToPay { get; set; }
        public string PaymentMethod { get; set; }
        public int? WayToPayId { get; set; }
        public int? PaymentMethodId { get; set; }
        public int? CreditNoteConceptId { get; set; }
        public string SATTipoRelacion { get; set; }
        public string SATUsoCFDI { get; set; }
        public bool SendMailUser { get; set; }
        public bool SendMailCustomer { get; set; }
        public string UUID { get; set; }
        public string UUID_Relacionado { get; set; }
        public decimal? SubTotal { get; set; }
        public decimal? TotalTaxes { get; set; }
        public decimal? Total { get; set; }
        public decimal? AmountMoneyUSD { get; set; }
        public decimal? AmountMoneyMNX { get; set; }
        public decimal? ExchangeRate { get; set; }
        public decimal? IVA { get; set; }
        public int StatusID { get; set; }
        public string Status { get; set; }
        public bool? ZeroRate { get; set; }

        public bool InEnglish { get; set; }

        public CreditNoteReturnVM(CFDI_Invoice invoice,bool Fac )
        { 
            this.InvoiceId = invoice.Id;
            this.FolioInvoice = string.Format("{0}{1}", invoice.Company.CompanyStartFolio.PrefixInvoice, invoice.Folio);
            this.DateInvoice = string.Format("{0:yyyy-MM-dd}", invoice.Created_Date); 
            this.AmountMoney = decimal.Parse(string.Format("{0:0.0000}", invoice.ToPay )); 
            this.CustomerId = invoice.Customer.Id;
            this.Foreign = invoice.Customer.Foreign;

            if (invoice.InvoiceStatus != null)
                this.Status = invoice.InvoiceStatus.Name;
            this.StatusID = invoice.InvoiceStatusId_FK;
        }

        public CreditNoteReturnVM(CFDI_Invoice cnr)
        {
            this.InvoiceId = cnr.Id;
            this.FolioInvoice = string.Format("{0}{1}", cnr.Company.CompanyStartFolio.PrefixInvoice, cnr.Folio);
            this.DateInvoice = string.Format("{0:yyyy-MM-dd}", cnr.Created_Date);
            this.AmountMoney = decimal.Parse(string.Format("{0:0.0000}", cnr.ToPay));
            this.CustomerId = cnr.Customer.Id;
            this.Foreign = cnr.Customer.Foreign; 
            this.CompanyId = cnr.Cat_CompanyId_FK;
            this.CustomerId = cnr.Customer.Id;
            this.WayToPayId = cnr.Cat_SAT_WayToPayId_FK;
            this.CreditNoteConceptId = cnr.CAT_CreditNoteConceptId_FK;
            this.PaymentMethodId = cnr.Cat_SAT_PaymentMethodId_FK;
            this.CurrencyId = cnr.Cat_CurrencyId_FK;
            this.Observations = cnr.Observations;
            this.Date = cnr.Created_Date;
            this.User = cnr.User.UserName;
            this.FolioCreditNotereturn = string.Format("{0}{1}" , cnr.Company.CompanyStartFolio.PrefixCreditNote,cnr.Folio );
            this.UUID = cnr.UUID;

            if(cnr.InvoiceStatus !=null)
            this.Status = cnr.InvoiceStatus.Name;
            this.StatusID = cnr.InvoiceStatusId_FK;

            if (cnr.InvoiceRelationNC.Count()!=0)
            this.UUID_Relacionado = cnr.InvoiceRelationNC.FirstOrDefault().Invoice_OR.UUID;


            if (cnr.CFDI_InvoiceItem != null)
            {
                List<CreditNoteReturnItemsVM> Lstitems = new List<CreditNoteReturnItemsVM>();
                foreach (var item in cnr.CFDI_InvoiceItem)
                    Lstitems.Add(new CreditNoteReturnItemsVM(item));
                this.ListItems = Lstitems;
                this.CreditNoteReturnItemsJson = Json.Encode(this.ListItems);
            }

            this.ZeroRate = cnr.ZeroRate;
            this.Total = cnr.Total;
            this.SubTotal = cnr.SubTotal;
            this.TotalTaxes = this.Total - this.SubTotal;
            this.IVA = cnr.IVA;
        }
        
        public CreditNoteReturnVM(CFDI_Invoice cN, decimal IVA, Currency USD, Currency MNX)
        {
            Customer Customer = cN.Customer;
            this.Id = cN.Id;
            if (cN.InvoiceRelationNC.Count > 0)
            {
                if (cN.InvoiceRelationNC.FirstOrDefault().Invoice_OR != null)
                {
                    int FolioOr = cN.InvoiceRelationNC.FirstOrDefault().Invoice_OR.Folio;
                    int FolioAp = cN.InvoiceRelationNC.FirstOrDefault().Invoice_AP.Folio;
                    this.InvoiceId = cN.InvoiceRelationNC.FirstOrDefault().InvoiceId_OR;
                    this.FolioInvoice = string.Format("{0}{1}", cN.Company.CompanyStartFolio.PrefixInvoice, FolioOr);
                    this.FolioInvoiceAP = string.Format("{0}{1}", cN.Company.CompanyStartFolio.PrefixInvoice, FolioAp);
                }
            }
            this.FolioCreditNotereturn = string.Format("{0}{1}", cN.Company.CompanyStartFolio.PrefixCreditNote, cN.Folio);
            this.CustomerId = Customer.Id;
            this.Customer = Customer.Name;
            this.Date = cN.Created_Date; 
            this.Total = cN.Total;
            this.UUID = cN.UUID;

            decimal USD_EX = USD.ExchangeRateHistoric.Any(s => s.Created_Date.Date == cN.Created_Date.Date)? USD.ExchangeRateHistoric.SingleOrDefault(s => s.Created_Date.Date == cN.Created_Date.Date).ExchangeRate:1;

            if (cN.Cat_CurrencyId_FK == 2)
            {
                this.AmountMoneyUSD = this.Total.Value;
                this.AmountMoneyMNX = (this.Total * cN.ExchangeRate); 
            }
            else
            {
                this.AmountMoneyMNX = this.Total.Value;
                this.AmountMoneyUSD = (this.Total / USD_EX); 
            } 

            this.Status = cN.InvoiceStatus.Name;
            this.StatusID = cN.InvoiceStatusId_FK; 

            List<CreditNoteReturnItemsVM> vmlist = new List<CreditNoteReturnItemsVM>();
            if (cN.CFDI_InvoiceItem != null)
            {
                foreach (var item in cN.CFDI_InvoiceItem)
                    vmlist.Add(new CreditNoteReturnItemsVM(item,0, USD, MNX));
                this.ListItems = vmlist;  
            }
        }


        public CreditNoteReturnVM(CFDI_Invoice cN, decimal IVA, Currency USD, Currency MNX,bool Fac)
        {
            Customer Customer = cN.Customer;
            this.Id = cN.Id; 
            this.FolioCreditNotereturn = string.Format("{0}{1}", cN.Company.CompanyStartFolio.PrefixInvoice, cN.Folio);
            this.Customer = Customer.Name;
            this.Date = cN.Created_Date;
            this.Total = cN.Total;
            this.UUID = cN.UUID;

            decimal USD_EX = USD.ExchangeRateHistoric.SingleOrDefault(s => s.Created_Date.Date == cN.Created_Date.Date).ExchangeRate;

            if (cN.Cat_CurrencyId_FK == 2)
            {
                this.AmountMoneyUSD = this.Total.Value;
                this.AmountMoneyMNX = (this.Total * cN.ExchangeRate);
            }
            else
            {
                this.AmountMoneyMNX = this.Total.Value;
                this.AmountMoneyUSD = (this.Total / USD_EX);
            }

            this.Status = cN.InvoiceStatus.Name;
            this.StatusID = cN.InvoiceStatusId_FK;


            List<CreditNoteReturnItemsVM> vmlist = new List<CreditNoteReturnItemsVM>();
            if (cN.CFDI_InvoiceItem != null)
            {
                foreach (var item in cN.CFDI_InvoiceItem)
                    vmlist.Add(new CreditNoteReturnItemsVM(item, 0, USD, MNX));
                this.ListItems = vmlist;
            }
        }

        public CreditNoteReturnVM() { }
        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new CreditNoteReturnVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}