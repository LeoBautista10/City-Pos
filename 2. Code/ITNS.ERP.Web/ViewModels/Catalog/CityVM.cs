using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class CityVM: IValidatableObject
    {
        public int Id { get; set; }
        public int? CountryId { get; set; }
        public string Country { get; set; }
        public int? StateId { get; set; }
        public string State { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Head { get; set; }
        public bool Active { get; set; }
        public string SAT_Code { get; set; }

        public CityVM(City c)
        {
            this.Id = c.Id;
            this.CountryId = c.State.Country.Id;
            this.Country = c.State.Country.Name;
            this.StateId = c.Cat_StateId_FK;
            this.State = c.State.Name;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Head = c.Head;
            this.Active = c.Active;
            this.SAT_Code = c.SAT_Code;
        }

        public CityVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CityVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}