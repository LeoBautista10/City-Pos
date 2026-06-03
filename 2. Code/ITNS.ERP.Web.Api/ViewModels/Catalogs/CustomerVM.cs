using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Catalogs
{
    public class CustomerVM
    {
        public int? Id { get; set; }
        public int? Cat_CompanyId { get; set; }
        public bool Foreign { get; set; }
        public string RFC { get; set; }
        public string Code { get; set; }
        public bool AutogenerateFoliolCode { get; set; }
        public string Name { get; set; }
        public int? Cat_PaymentTermsId { get; set; }
        public string PaymentTerm { get; set; }
        public int? Cat_SAT_WayToPayId { get; set; }
        public string SAT_WayToPay { get; set; }
        public int? Cat_SAT_UseCFDIId { get; set; }
        public string SAT_UseCDI { get; set; }
        public int? Cat_SAT_PaymentMethodId { get; set; }
        public string PaymentMethod { get; set; }
        public int? Cat_CurrencyId { get; set; }
        public string Currency { get; set; }
        public int? Cat_CountryId { get; set; }
        public string Country { get; set; }
        public int? Cat_StateId { get; set; }
        public string State { get; set; }
        public int? Cat_CityId { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public string PhoneNumber { get; set; }
        public int? Admin_UserManagerId { get; set; }
        public string Contact_Name { get; set; }
        public string Email { get; set; }
        public bool UserInSystem { get; set; }
        public bool Active { get; set; }
        public bool Factoring { get; set; }
        public string FullAddres { get; set; }
        public int? AccountId { get; set; }

        public int? Cat_IncotermId { get; set; }
        public bool ReportES_IN { get; set; }
        public int? Cat_ImmexId { get; set; }
        public bool Suspended { get; set; }
        public bool CXC_Expired { get; set; }

        public int? Index { get; set; }
        public bool CreditLimit { get; set; }
        public decimal CreditLimitValue { get; set; }
        public decimal CreditUsed { get; set; }
        public decimal CreditAvailable { get; set; }
        public bool CreditExceded { get; set; }
        public int? CustomerTypeId { get; set; }
        public string CustomerTypeName { get; set; }
        public int? AccountUSD_Id { get; set; }
        public string Seller { get; set; }
        public bool ExternalEmailSend { get; set; }

        //public CustomerBillToVM CustomerBillTo { get; set; }
        //public List<CustomerShipToVM> CustomerShipTo { get; set; }

        public decimal? TotalInvoiced { get; set; }
    }
}