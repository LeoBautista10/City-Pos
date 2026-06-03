using ITNS.ERP.Model;

using ITNS.ERP.Localization;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Services.ReportsServices.Entities.Customer
{
    public partial class CustomerVM
    {
        public string Code { get; set; }
        public string  RFC { get; set; }
        public string  Name { get; set; }
        public string  LegalName { get; set; }
        public string  Currency { get; set; }
        public string  Seller { get; set; }
        public string PaymentMethodCode { get; set; }
        public string PaymentMethod { get; set; }
        public string WayToPayCode { get; set; }
        public string  WayToPay { get; set; }
        public string UseOfCFDICode { get; set; }
        public string  UseOfCFDI { get; set; }
        public string TaxRegimeCode { get; set; }
        public string  TaxRegime { get; set; }
       public int CreditDays { get; set; }
                public decimal CreditLimit { get; set; }
        public decimal  CreditInvoiced { get; set; }
        public decimal  CreditUsed { get; set; }
        public decimal  CreditAvailable { get; set; }
        public bool  CreditExceeded { get; set; }
        public string  Country { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public string Email { get; set; }
        public bool Foreign { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedUser { get; set; }
        public string Region { get; set; }
        public string CustomerType { get; set; }
        public bool Active { get; set; }
        public string Comments { get; set; }
        public decimal insuranceCompanyCredit { get; set; }
        public decimal extraCredit { get; set; }
        public bool AutomaticInvoice { get; set; }
        public bool SuspendedBilling { get; set; } = false;
        public bool Suspended { get; set; }
        public bool SuspendedOVRequerid { get; set; }
        public CustomerVM(Model.Customer c)
        {

            decimal CreditLimitValue = 0, TotalInvoiced = 0, CreditUsed = 0, CreditAvailable = 0, InsuranceCompanyCredit=0, ExtraCredit=0;
            if (c.CreditLimit)
            {
                InsuranceCompanyCredit = c.InsuranceCompanyCredit??0;
                ExtraCredit = c.ExtraCredit ?? 0;
                CreditLimitValue = c.CreditLimitValue;
                TotalInvoiced = c.CFDI_Invoice.Where(a => a.Cat_SAT_TypeDocumentId_FK == 1 && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 2 || a.InvoiceStatusId_FK == 6)).Sum(a => a.ToPay * a.ExchangeRate);
                CreditUsed = c.CreditUsed;
                CreditAvailable = CreditLimitValue - CreditUsed;
            }


            this.Code = c.Code;
            this.RFC = c.RFC;
            this.Name = c.Name;
            this.LegalName = c.CustomerBillTo?.LegalName;
            this.Currency = c.Currency?.Code;
            this.PaymentMethodCode = c.SAT_PaymentMethod?.Code;
            this.PaymentMethod = c.SAT_PaymentMethod?.Name;
            this.WayToPayCode = c.SAT_WayToPay?.Code;
            this.WayToPay = c.SAT_WayToPay?.Name;
            this.UseOfCFDICode = c.SAT_UseCFDI?.Code;
            this.UseOfCFDI = c.SAT_UseCFDI?.Description;
            this.TaxRegimeCode = c.SAT_TaxRegime?.Code;
            this.TaxRegime = c.SAT_TaxRegime?.Name;
            this.CreditDays = (c.PaymentTerms?.Days)??0;
            this.CreditLimit = CreditLimitValue;
            this.CreditInvoiced = TotalInvoiced;
            this.CreditUsed = CreditUsed;
            this.CreditAvailable = CreditAvailable;
            this.CreditExceeded = TotalInvoiced > CreditLimitValue;
            this.Country = c.City?.State.Country.Name;
            this.State = c.City?.State.Name;
            this.City = c.City?.Name;
            this.Street = c.Street;
            this.OutdoorNumber = c.OutdoorNumber;
            this.InteriorNumber = c.InteriorNumber;
            this.Colony = c.Colony;
            this.PostalCode = c.PostalCode;
            this.Email = c.Email;
            this.Foreign = c.Foreign;
            this.CreatedDate = c.Created_Date;
            this.CustomerType = c.CustomerType?.Name;
            this.Active = c.Active;
            this.Comments = c.Comments;
            this.insuranceCompanyCredit = InsuranceCompanyCredit;
            this.extraCredit = ExtraCredit;
            this.Seller = c.User != null ? string.Format("{0} {1}", c.User.Name, c.User.LastName) : "";

            this.Suspended = c.Suspended;
            this.AutomaticInvoice = c.Company.CompanySystemAlteration.AutomaticInvoice && c.AutomaticInvoice;
            this.SuspendedOVRequerid = c.SuspendedOVRequerid;
            this.SuspendedBilling = c.SuspendedBilling;
            this.Region = c.Region?.Name;

        }

        public CustomerVM() { }

     

     
    }
}