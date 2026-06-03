using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Catalog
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

        public IDictionary<string, string> GetNames()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.Code)] = Resource.Code,
                [MemberInfoGetting.GetMemberName(() => this.LegalName)] = Resource.Name,
        
                [MemberInfoGetting.GetMemberName(() => this.Cat_CountryId)] = Resource.Country,
                [MemberInfoGetting.GetMemberName(() => this.Cat_StateId)] = Resource.State,
                [MemberInfoGetting.GetMemberName(() => this.Cat_CityId)] = Resource.City,
                [MemberInfoGetting.GetMemberName(() => this.Street)] = Resource.Street,
                [MemberInfoGetting.GetMemberName(() => this.ReferenceStreet)] = Resource.ReferenceStreet,
                [MemberInfoGetting.GetMemberName(() => this.OutdoorNumber)] = Resource.OutdoorNumber,
                [MemberInfoGetting.GetMemberName(() => this.InteriorNumber)] = Resource.InteriorNumber,
                [MemberInfoGetting.GetMemberName(() => this.Colony)] = Resource.Colony,
                [MemberInfoGetting.GetMemberName(() => this.PostalCode)] = Resource.ZipCode,
             
                [MemberInfoGetting.GetMemberName(() => this.RFC)] = Resource.RFC,
                




            };

            return Dic;
        }
    }
}