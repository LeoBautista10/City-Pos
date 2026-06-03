using ITNS.ERP.Services.Credit.Enums;
using ITNS.ERP.Services.Credit.Validations.HeyBanco.Massive_Operations;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.Massive_Operations.Create
{
    public class HeyBankCreateMassiveOperationsVM : IValidatableObject
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public DAASOperationType operationType { get; set; }
        public DAASCreateMassiveOperationsFileVM file { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new HeyBankCreateMassiveOperationsValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
    public class DAASCreateMassiveOperationsFileVM
    {
        public string content { get; set; }
        public string name { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public FileFormat format { get; set; }
    }
}
