using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class ReasonVM : CommonCat, IValidatableObject
    {
        public int? Group { get; set; }

        public ReasonVM(Reason i)
        {
            this.Id = i.Id;
            this.Code = i.Code;
            this.Name = i.Name;
            this.Active = i.Active;
            this.Group = i.Group;
            this.Description = i.Description;
        }

        public ReasonVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ReasonVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}