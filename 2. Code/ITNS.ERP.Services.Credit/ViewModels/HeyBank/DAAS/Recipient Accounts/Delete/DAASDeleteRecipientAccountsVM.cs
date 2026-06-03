using ITNS.ERP.Services.Credit.Validations.HeyBanco.DAAS.Recipient_Accounts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Recipient_Accounts.Delete
{
    public class DAASDeleteRecipientAccountsVM
    {
        public List<DAASDeleteRecipientAccountsRecipientVM> recipientAccounts { get; set; }
        public List<DAASRecipientAccountsDynamicValueVM> dynamicValues { get; set; }
    }
    public class DAASDeleteRecipientAccountsRecipientVM : IValidatableObject
    {
        public string accountNumber { get; set; }
        public string recipientAccountId { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new DAASDeleteRecipientAccountsValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }

}
