using ITNS.ERP.Web.Validations.Catalog.Ecommerce;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class EcommerceCatGroupVM : GenericCatalogVM, IValidatableObject
    {
        public EcommerceCatGroupVM(Model.Ecommerce_Cat_Group s)
        {
            this.Id = s.Id;
            this.Code = s.Code;
            this.Name = s.Name;
            this.Active = s.Active;
            this.Description = s.Description;
            
        }
        public EcommerceCatGroupVM() { }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new EcommerceCatGroupVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}