using ITNS.ERP.Services.Credit.Enums;
using ITNS.ERP.Services.Credit.Validations.HeyBanco.VAAS.Account_Holder_Validations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.VAAS.AccountValidations.Create
{
    public class VAASCreateAccountValidationsVM
    {
        public string issuerAccountNumber { get; set; }
        public List<VAASCreateAccountValidationsRecipientVM> recipientAccounts { get; set; }
    }
    public class VAASCreateAccountValidationsRecipientVM : IValidatableObject
    {
        public string accountNumber { get; set; }
        public VAASTypeAccount accountTypeId { get; set; }
        public string description { get; set; }
        public string financialEntityId { get; set; }
        public string numericalReference { get; set; }
        public string beneficiaryName { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new VAASCreateAccountValidationsRecipientValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}
