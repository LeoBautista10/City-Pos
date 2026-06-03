using ITNS.ERP.Web.Validations.Catalog.Taxes;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class TaxesVM : IValidatableObject
    {
        public int? Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        public TaxesVM(Model.Taxes t)
        {
            this.Id = t.Id;
            this.Code = t.Code;
            this.Name = t.Name;
            this.Description = t.Description;
            this.Active = t.Active;
        }

        public TaxesVM() { }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new TaxesVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}