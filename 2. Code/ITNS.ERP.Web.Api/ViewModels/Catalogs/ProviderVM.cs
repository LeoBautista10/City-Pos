using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Catalogs
{
    public class ProviderVM
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public bool CodeAutogenerate { get; set; }
        public string Name { get; set; }
        public string RFC { get; set; }
        public string LegalName { get; set; }
        public int? PaymentTermId { get; set; }
        public string PaymentTerm { get; set; }
        public int? CurrencyId { get; set; }
        public string Currency { get; set; }
        public int? AccountId { get; set; }
        public int? AccountUSDId { get; set; }
        public string Account { get; set; }
        public int? CityId { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public int? PostalCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Contact { get; set; }
        public string Email { get; set; }
        public bool Active { get; set; }
        public string FullAddres { get; set; }
        public int? CountryId { get; set; }
        public int? StateId { get; set; }
        public int? UserInChargeId { get; set; }
        public bool Foreign { get; set; }
        public bool ProviderForInvoice { get; set; }
        public int? CompanyId { get; set; }
        public bool ProviderIssuesInvoices { get; set; }
        public bool Indirect { get; set; }
        public bool Retention { get; set; }
        public bool Factoring { get; set; }
        public IEnumerable<int> GroupIds { get; set; }
        public string Groups { get; set; }
        public int? AccountAAId { get; set; }
        public int? AccountPedId { get; set; }
        public int? Account_ExpenseId { get; set; }
        public bool CustomsBroker { get; set; }

        public string Shipto_Name_Address { get; set; }
        public int? Shipto_CountryId { get; set; }
        public int? Shipto_StateId { get; set; }
        public int? Shipto_Cat_CityId { get; set; }
        public string Shipto_Street { get; set; }
        public string Shipto_OutdoorNumber { get; set; }
        public string Shipto_InteriorNumber { get; set; }
        public string Shipto_ReferenceStreet { get; set; }
        public string Shipto_Colony { get; set; }
        public int? Shipto_PostalCode { get; set; }
        public string Shipto_PhoneNumber { get; set; }
        public int? Index { get; set; }
        public int? AccountEURId { get; set; }
        public bool ExternalEmailSend { get; set; }
        public string AccountToPaid_USD { get; set; }
        public string AccountToPaid_EUR { get; set; }
        public string AccountToPaid_MXN { get; set; }

        public ProviderVM() { }
    }
}