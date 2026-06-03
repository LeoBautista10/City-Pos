using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class PolicyTypeVM : IValidatableObject
    {

        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        public PolicyTypeVM(PolicyType m)
        {
            this.Id = m.Id;
            this.Code = m.Code;
            this.Name = m.Name;
            this.Description = m.Description;
            this.Active = m.Active;

        }

        public PolicyTypeVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new PolicyTypeVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}