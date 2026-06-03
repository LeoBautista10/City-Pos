using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale.Sync_SellerCenters
{
    public class Sale_Ship_ToVM
    {
        public int Cat_CustomerId { get; set; }
        public string Name { get; set; }
        public int? Cat_CityId { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public string PhoneNumber { get; set; }
        public bool Active { get; set; }
        public int? TypeOperationId { get; set; }
        public string CodeImmex { get; set; }
        public string TAxId { get; set; }
        public int? Cat_LegentInvoiceId{ get; set; }

   
        public string CustomerEmailId { get; set; }
        public int? SellerCenterId { get; set; }
        public string City { get; set; }
        public string State { get; set; }


        public Sale_Ship_ToVM() { }

    }
}