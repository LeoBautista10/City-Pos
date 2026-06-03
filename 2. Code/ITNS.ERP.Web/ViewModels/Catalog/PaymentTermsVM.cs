using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class PaymentTermsVM : CommonCat, IValidatableObject
    {
        
        public int? Days { get; set; }
        
        public PaymentTermsVM(PaymentTerms p)
        {
            this.Id = p.Id;
            this.Code = p.Code;
            this.Name = p.Name;
            this.Days = p.Days;
            this.Active = p.Active;
            this.Cat_CompanyId_FK = p.Cat_CompanyId_FK;
            this.Description = p.Description;
        }
        public PaymentTermsVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new PaymentTermVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}