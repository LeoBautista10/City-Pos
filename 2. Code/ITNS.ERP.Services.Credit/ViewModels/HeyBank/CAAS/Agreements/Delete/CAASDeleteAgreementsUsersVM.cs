using ITNS.ERP.Services.Credit.Validations.HeyBanco.DAAS.Interbank_Transfer;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.CAAS.Agreements.Delete
{
    public class CAASDeleteAgreementsUsersVM : IValidatableObject
    {
        public int userId { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CAASDeleteAgreementsUsersValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}
