using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class RecargasRegionVM : IValidatableObject
    {
        public int? Id { get; set; }
        public string Code { get; set; }
        public string Value { get; set; }
        public bool Active { get; set; }
        public RecargasRegionVM() { }

        public RecargasRegionVM(POS_RecargasRegion a) 
        {
            this.Id = a.Id;
            this.Code = a.Code;
            this.Value = a.Value;
            this.Active = a.Active;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new RecargasRegionVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}