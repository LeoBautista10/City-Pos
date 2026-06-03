using ITNS.ERP.Services.Credit.Enums;
using ITNS.ERP.Services.Credit.Validations.HeyBanco.CAAS.Agreements;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.CAAS.Agreements.Create
{
    public class CAASCreateAgreementsUsersVM : IValidatableObject
    {
        public string fullName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string alias { get; set; }
        public string rfc { get; set; }
        public string accountNumber { get; set; }
        [JsonConverter(typeof(CustomStringEnumConverter))]
        public CAASAccountType accountType { get; set; }
        public string email { get; set; }
        public decimal minimumAmount { get; set; }
        public decimal maximumAmount { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CAASCreateAgreementsUsersValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}
public class CustomStringEnumConverter : StringEnumConverter
{
    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        var enumText = value.ToString().Replace("_", " ");
        writer.WriteValue(enumText);
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        var enumText = reader.Value.ToString().Replace(" ", "_");
        return Enum.Parse(objectType, enumText, ignoreCase: true);
    }
}
