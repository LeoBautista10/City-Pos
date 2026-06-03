using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class CustomAgentVM
    {
        public string Name { get; set; }
        public int Cat_CityId { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public int PostalCode { get; set; }
        public string PhoneNumber { get; set; }

        public CustomAgentVM(Model.Provider a)
        {
            this.Name = a.Shipto_Name_Address;// Name;
            this.Cat_CityId = a.Shipto_Cat_CityId_FK==null?0: a.Shipto_Cat_CityId_FK.Value;
            this.City = a.Shipto_City == null ? "" : a.Shipto_City.Name;
            this.State = a.Shipto_City == null ? "" : a.Shipto_City.State.Name;
            this.Country = a.Shipto_City == null ? "" : a.Shipto_City.State.Country.Name;
            this.Street = a.Shipto_Street;
            this.OutdoorNumber = a.Shipto_OutdoorNumber;
            this.InteriorNumber = a.Shipto_InteriorNumber;
            this.ReferenceStreet = a.Shipto_ReferenceStreet;
            this.Colony = a.Shipto_Colony;
            this.PostalCode = a.Shipto_PostalCode==null?0: a.Shipto_PostalCode.Value;
            this.PhoneNumber = a.Shipto_PhoneNumber;
        }

        public CustomAgentVM() { }
    }
}