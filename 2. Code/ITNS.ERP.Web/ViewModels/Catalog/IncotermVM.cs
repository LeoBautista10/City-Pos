using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class IncotermVM: CommonCat, IValidatableObject
    {
        public bool ShipTo { get; set; }
        
        public IncotermVM(Incoterm i)
        {
            this.Id = i.Id;
            this.Code = i.Code;
            this.Name = i.Name;
            this.Active = i.Active;
            this.ShipTo = i.ShipTo;
            this.Description = i.Description;
        }

        public IncotermVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new IncotermVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}