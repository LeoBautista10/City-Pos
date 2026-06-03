using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class FiscalAddressVM : IValidatableObject
    {
        public int? Id { get; set; }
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
        public bool Active { get; set; }
        public string FullAddres { get; set; }


        public FiscalAddressVM() { }
        public FiscalAddressVM(FiscalAddress FA)
        {
            this.Id = FA.Id;
            this.RFC = FA.RFC;
            this.LegalName = FA.LegalName;
            this.FullAddres = FA.FullAddres;
            this.Active = FA.Active;
            this.Cat_CountryId = FA.City.State.Cat_CountryId_FK;
            this.Cat_StateId = FA.City.Cat_StateId_FK;
            this.Cat_CityId = FA.Cat_CityId_FK;
            this.Street = FA.Street;
            this.OutdoorNumber = FA.OutdoorNumber;
            this.InteriorNumber = FA.InteriorNumber;
            this.ReferenceStreet = FA.ReferenceStreet;
            this.Colony = FA.Colony;
            this.PostalCode = FA.PostalCode;
            this.Active = FA.Active;
        }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new FiscalAddressVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}