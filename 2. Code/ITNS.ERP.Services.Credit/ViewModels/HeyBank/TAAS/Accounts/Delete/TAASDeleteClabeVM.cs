using ITNS.ERP.Services.Credit.Validations.HeyBanco.TAAS.Accounts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.TAAS.Accounts.Delete
{
    public class TAASDeleteClabeVM : IValidatableObject
    {
        public string accountId { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new TAASDeleteValidatorClabeVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}
