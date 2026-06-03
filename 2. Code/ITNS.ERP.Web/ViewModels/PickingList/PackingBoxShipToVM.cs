using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.PickingList
{
    public class PackingBoxShipToVM
    {  
        public PackingBoxShipToVM() { }


        public int? Id { get; set; } 
        public int PackingBoxId { get; set; }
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
        public string FullAddres { get; set; }
        public string Phones { get; set; }


        public string Txt_Country { get; set; }
        public string Txt_State { get; set; }
        public string Txt_City { get; set; }


        public PackingBoxShipToVM(PackingBox_ShipTo vm ) 
        {
            this.Name = vm.Name;
            this.Id = vm.Id;
            this.Cat_CountryId = vm.City?.State?.Cat_CountryId_FK;
            this.Country = vm.City?.State?.Country?.Name;
            this.Cat_StateId = vm.City?.Cat_StateId_FK;
            this.State = vm.City?.State?.Name;
            this.Cat_CityId = vm.Cat_CityId_FK;
            this.City = vm.City?.Name; 
            this.Colony = vm.Colony;
            this.Street = vm.Street;
            this.ReferenceStreet = vm.ReferenceStreet;
            this.OutdoorNumber = vm.OutdoorNumber;
            this.InteriorNumber = vm.InteriorNumber; 
            this.PostalCode = vm.PostalCode;
            this.FullAddres = vm.FullAddres;
            this.Phones = vm.PhoneNumber;
            this.PackingBoxId = vm.PB_PackingBoxId_FK;
            this.Txt_City = vm.Txt_City;
            this.Txt_State = vm.Txt_State;
            this.Txt_Country = vm.Txt_Country;
        }

        public PackingBoxShipToVM(CustomerShipTo vm)
        {
            this.Name = vm.Name;
            this.Id = 0;
            this.Cat_CountryId = vm.City?.State?.Cat_CountryId_FK;
            this.Country = vm.City?.State?.Country?.Name;
            this.Cat_StateId = vm.City?.Cat_StateId_FK;
            this.State = vm.City?.State?.Name;
            this.Cat_CityId = vm.Cat_CityId_FK;
            this.City = vm.City?.Name;
            this.Colony = vm.Colony;
            this.Street = vm.Street;
            this.ReferenceStreet = vm.ReferenceStreet;
            this.OutdoorNumber = vm.OutdoorNumber;
            this.InteriorNumber = vm.InteriorNumber;
            this.PostalCode = vm.PostalCode;
            this.FullAddres = vm.FullAddres;
            this.Phones = vm.PhoneNumber;
            this.Txt_City = vm.Txt_City;
            this.Txt_State = vm.Txt_State;
            this.Txt_Country = vm.Txt_Country;
        }

        public PackingBoxShipToVM(Company vm)
        {
            this.Name = vm.Name;
            this.Id = vm.Id;
            this.Cat_CountryId = vm.City?.State?.Cat_CountryId_FK;
            this.Country = vm.City?.State?.Country?.Name;
            this.Cat_StateId = vm.City?.Cat_StateId_FK;
            this.State = vm.City?.State?.Name;
            this.Cat_CityId = vm.Cat_CityId_FK;
            this.City = vm.City?.Name;
            this.Colony = vm.Colony;
            this.Street = vm.Street;
            this.ReferenceStreet = vm.ReferenceStreet;
            this.OutdoorNumber = vm.OutdoorNumber;
            this.InteriorNumber = vm.InteriorNumber;
            this.PostalCode = vm.PostalCode;
            this.FullAddres = vm.FullAddres;
            this.Phones = vm.PhoneNumber; 
        }
    }
}