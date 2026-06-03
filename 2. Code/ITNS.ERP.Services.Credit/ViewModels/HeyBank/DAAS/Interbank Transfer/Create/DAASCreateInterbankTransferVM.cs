using ITNS.ERP.Services.Credit.Enums;
using ITNS.ERP.Services.Credit.Validations.HeyBanco.DAAS.Interbank_Transfer;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Interbank_Transfer.Create
{
    public class DAASCreateInterbankTransferVM : IValidatableObject
    {
        public string issuerAccountNumber { get; set; }
        public string recipientAccountId { get; set; }
        public decimal amount { get; set; }
        public string concept { get; set; }
        public string numericalReference { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public DAASTypeTransfer type { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new DAASCreateInterbankTransferValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}
