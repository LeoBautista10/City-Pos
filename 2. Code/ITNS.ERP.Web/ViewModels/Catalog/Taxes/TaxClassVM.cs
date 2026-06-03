using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog.Taxes;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Catalog.Taxes
{
    public class TaxClassVM : IValidatableObject
    {
        public int? Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        public TaxClassVM(TaxClass tc)
        {
            this.Id = tc.Id;
            this.Code = tc.Code;
            this.Name = tc.Name;
            this.Description = tc.Description;
            this.Active = tc.Active;
        }

        public TaxClassVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new TaxClassVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}