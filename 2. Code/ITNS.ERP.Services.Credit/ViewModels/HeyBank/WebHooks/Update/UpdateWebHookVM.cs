using ITNS.ERP.Services.Credit.Validations.HeyBanco.WebHooks.Update;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.WebHooks.Update
{
    public class UpdateWebHookBaseVM
    {
        public string authenticationType { get; set; }
        public string notificationUrl { get; set; }
        public string authorizationUrl { get; set; }

        public UpdateWebHookBaseVM() { }

    }

    public class UpdateWebHookOAuthVM : UpdateWebHookBaseVM, IValidatableObject
    {
        public string clientId { get; set; }
        public string clientSecret { get; set; }
        public string authenticationUrl { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new UpdateWebHookOAuthValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }

    public class UpdateWebHookApiKeyVM : UpdateWebHookBaseVM, IValidatableObject
    {
        public string token { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new UpdateWebHookApiKeyValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}
