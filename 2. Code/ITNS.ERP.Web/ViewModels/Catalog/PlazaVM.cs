using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class PlazaVM : IValidatableObject
    {
        public int? Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Legend { get; set; } 
        public bool Active { get; set; }

        public PlazaVM(Model.Plaza b)
        {

            this.Id = b.Id;
            this.Code = b.Code;
            this.Name = b.Name;
            this.Description = b.Description;
            this.Active = b.Active;
            this.Legend = b.Legend;
          
        }

        public PlazaVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new PlazaVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}