using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale.Sync_SellerCenters
{
    public class Sale_Invoice_ToVM
    {
        public Sale_Invoice_ToVM() { }

        public int SA_SaleId { get; set; }

        public string RFC { get; set; }
        public int? SAT_PaymentMethodId { get; set; }
        public string PaymentMethod { get; set; }
        public int? SAT_UseCfdiId { get; set; }
        public string UseCfdi { get; set; }
        public string LegalName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Phone2 { get; set; }

        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string Address4 { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public int? Cat_CityId { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string ReferenceStreet { get; set; }

    }
}