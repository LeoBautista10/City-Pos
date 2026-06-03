using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class UnitOfMeasureVM:IValidatableObject
    {

        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public string CodeSAT { get; set; }
        public string CodeDesacriptionSAT { get; set; }

        public UnitOfMeasureVM(UnitOfMeasure m)
        {
            this.Id = m.Id;
            this.Code = m.Code;
            this.Name = m.Name;
            this.Active = m.Active;
            this.CodeSAT = m.CodeSat;
            this.CodeDesacriptionSAT = m.DescriptionSAT;

        }

        public UnitOfMeasureVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new UnitOfMeasureVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}