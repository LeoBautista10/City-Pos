using ITNS.ERP.Services.Credit.Enums;
using ITNS.ERP.Services.Credit.Validations.HeyBanco.CAAS.Agreements;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Interbank_Transfer.Create;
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
    public class CAASCreateAgreementsCollectionsVM : IValidatableObject
    {
        public int userId { get; set; }
        public string reference { get; set; }
        public decimal amount { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public Periodicity periodicityId { get; set; }

        [JsonConverter(typeof(DateFormatConverter), "yyyy-MM-dd")]
        public DateTime firstCollectionDate { get; set; }
        public CAASCreateAgreementsCollectionValidityVM collectionValidity { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CAASCreateAgreementsCollectionsValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }

    public class CAASCreateAgreementsCollectionValidityVM
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public CAASTypeAgreementsCollections type { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string validUntil { get; set; }


    }
    public class DateFormatConverter : JsonConverter<DateTime>
    {
        private readonly string _dateFormat;

        public DateFormatConverter(string dateFormat = "yyyy-MM-dd")
        {
            _dateFormat = dateFormat;
        }

        public override void WriteJson(JsonWriter writer, DateTime value, JsonSerializer serializer)
        {
            writer.WriteValue(value.ToString(_dateFormat));
        }

        public override DateTime ReadJson(JsonReader reader, Type objectType, DateTime existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            return DateTime.ParseExact((string)reader.Value, _dateFormat, System.Globalization.CultureInfo.InvariantCulture);
        }
    }

}
