using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Catalogs
{
    public class CustomerShipToVM
    {
        public int? SellerCcenterId { get; set; }
        public  int? CustomerId { get; set; }
        public string CustomerEmailId { get; set; }
        public string Name { get; set; }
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
        public string Phones { get; set; }
        public bool Active { get; set; }

        public CustomerShipToVM() { }

    }
}