using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class ProviderReciveFromVM
    {
        public int? Id { get; set; }
        public int? Cat_ProviderId { get; set; }
        public int? Cat_CountryId { get; set; }
        public int? Cat_StateId { get; set; }
        public int? Cat_CityId { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public string FullAddres { get; set; }
        public bool Active { get; set; }


        public ProviderReciveFromVM(ProviderReciveFrom PRF)
        {
            this.Id = PRF.Id;
            this.Cat_ProviderId = PRF.Cat_ProviderId_FK;
            this.Cat_CityId = PRF.Cat_CityId_FK;
            this.Cat_StateId = PRF.City.Cat_StateId_FK;
            this.Cat_CountryId = PRF.City.State.Cat_CountryId_FK;
            this.FullAddres = PRF.FullAddres;
            this.Active = PRF.Active;
            this.Street = PRF.Street;
            this.OutdoorNumber = PRF.OutdoorNumber;
            this.InteriorNumber = PRF.InteriorNumber;
            this.ReferenceStreet = PRF.ReferenceStreet;
            this.Colony = PRF.Colony;
            this.PostalCode = PRF.PostalCode;
            this.Active = PRF.Active;

        }
        public ProviderReciveFromVM()
        {

        }
    }
}