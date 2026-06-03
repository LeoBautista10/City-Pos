using ITNS.ERP.Services.Credit.Validations.HeyBanco.DAAS.Recipient_Accounts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Recipient_Accounts.Update
{
    public class DAASUpdateRecipientAccountsVM
    {
        public List<DAASUpdateRecipientAccountsRecipientVM> recipientAccounts { get; set; }
        public List<DAASRecipientAccountsDynamicValueVM> dynamicValues { get; set; }
    }

    public class DAASUpdateRecipientAccountsRecipientVM : IValidatableObject
    {
        public string alias { get; set; }
        public string email { get; set; }
        public string recipientAccountId { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new DAASUpdateRecipientAccountsValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}
