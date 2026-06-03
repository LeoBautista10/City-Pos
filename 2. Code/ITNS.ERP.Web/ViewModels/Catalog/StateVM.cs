using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class StateVM: IValidatableObject
    {
        public int? CountryID { get; set; }
        public int ID { get; set; }
        public string Name { get; set; }
        public string Abbreviated { get; set; }
        public string Code { get; set; }
        public string Country { get; set; }
        public bool Active { get; set; }
        public string CustomsCode { get; set; }
        public StateVM(State c)
        {
            this.ID = c.Id;
            this.CountryID = c.Cat_CountryId_FK;
            this.Country = c.Country.Name;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Abbreviated = c.Abbreviated;
            this.Active = c.Active;

            this.CustomsCode = c.CustomCode;

        }
        public StateVM() { }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new StateVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}