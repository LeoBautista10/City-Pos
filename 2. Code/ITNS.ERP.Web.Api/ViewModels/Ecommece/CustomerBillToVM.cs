using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels
{
    public class CustomerBillToVM
    {
        public string LegalName { get; set; }
        public int? Cat_CustomerId { get; set; }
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
        public string RFC { get; set; }
        public string Code { get; set; }
        public int? Index { get; set; }
        public string Phone { get; set; }

        public CustomerBillToVM(CustomerBillTo c)
        {
            this.Cat_CustomerId = c.Cat_CustomerId_FK;
            this.RFC = c.Customer.RFC;
            this.LegalName = c.LegalName;
            this.Cat_CountryId = c.City?.State.Cat_CountryId_FK;
            this.Country = c.City?.State.Country.Name;
            this.Cat_StateId = c.City?.Cat_StateId_FK;
            this.State = c.City?.State.Name;
            this.Cat_CityId = c.Cat_CityId_FK;
            this.City = c.City?.Name;
            this.Colony = c.Colony;
            this.Street = c.Street;
            this.OutdoorNumber = c.OutdoorNumber;
            this.InteriorNumber = c.InteriorNumber;
            this.ReferenceStreet = c.ReferenceStreet;
            this.PostalCode = c.PostalCode;
        }



        public CustomerBillToVM() { }
    }
}