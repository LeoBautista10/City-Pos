using ITNS.ERP.Services.Credit.Enums;
using ITNS.ERP.Services.Credit.Validations.HeyBanco.CAAS.Collections_Links;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.CAAS.Collection_Links.Create
{
    public class CAASCreateCollectionLinkVM : IValidatableObject
    {
        public string concept { get; set; }
        public decimal amount { get; set; }
        public NotificationType notificationType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string cellphone { get; set; }
        public int affiliationId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string email { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CAASCreateCollectionLinkValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}
