using ITNS.ERP.Services.Credit.Validations.HeyBanco.TAAS.Accounts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.TAAS.Accounts.Update
{
    public class TAASUpdateClabeVM : IValidatableObject
    {
        public string accountId { get; set; }
        public string alias { get; set; }
        public string email { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new TAASUpdateValidatorClabeVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}
