using ITNS.ERP.Services.Credit.Validations.HeyBanco.WebHooks.Create;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.WebHooks.Create
{
    public class CreateWebHookBaseVM 
    {
        public string authenticationType { get; set; }
        public string notificationUrl { get; set; }
        public string authorizationUrl { get; set; }
        public List<EventVM> events { get; set; }

        public CreateWebHookBaseVM(){ }

    }

    public class CreateWebHookOAuth : CreateWebHookBaseVM, IValidatableObject
    {
        public string clientId { get; set; }
        public string clientSecret { get; set; }
        public string authenticationUrl { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CreateWebHookOAuthValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }

    public class CreateWebHookApiKey : CreateWebHookBaseVM, IValidatableObject
    {
        public string token { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CreateWebHookApiKeyValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
    public class EventVM
    {
        public int id { get; set; }
    }
  
}
