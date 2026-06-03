using ITNS.ERP.Services.Credit.Enums;
using ITNS.ERP.Services.Credit.Validations.HeyBanco.DAAS.Recipient_Accounts;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Recipient_Accounts.Create
{
    public class DAASCreateRecipientAccountsVM
    {
        public List<DAASCreateRecipientAccountsRecipientVM> recipientAccounts { get; set; }
        public List<DAASRecipientAccountsDynamicValueVM> dynamicValues { get; set; }
    }
    public class DAASCreateRecipientAccountsRecipientVM : IValidatableObject
    {
        public string accountNumber { get; set; }
        public DAASTypeAccount accountType { get; set; }
        public string financialEntityId { get; set; }
        public string beneficiaryName { get; set; }
        public string alias { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string beneficiaryRFC { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string email { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new DAASCreateRecipientAccountsValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}
