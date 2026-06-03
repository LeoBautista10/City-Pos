using ITNS.ERP.Model.Catalog;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using ITNS.ERP.Web.Validations.Catalog;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class TypeRequestVM : IValidatableObject
    {
        public int? Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int Order { get; set; }
        public bool Active { get; set; }

        public TypeRequestVM(TypeRequest tr)
        {
            this.Id = tr.Id;
            this.Code = tr.Code;
            this.Name = tr.Name;
            this.Order = tr.Order;
            this.Active = tr.Active;
        }

        public TypeRequestVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new TypeRequestVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}