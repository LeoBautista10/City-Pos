using ITNS.ERP.Services.Credit.Enums;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Interbank_Transfer.Create;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Converters;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using ITNS.ERP.Services.Credit.Validations.HeyBanco.DAAS.Internal_Transfers;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Internal_Transfers.Create
{
    public class DAASCreateInternalTransferSchedulesVM : IValidatableObject
    {
        public string issuerAccountNumber { get; set; }
        public string recipientAccountId { get; set; }
        public decimal amount { get; set; }
        public string transferDescription { get; set; }
        public SendReminderType sendReminder { get; set; }
        public DAASCreateInternalTransferScheduleVM schedule { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new DAASCreateInternalTransferSchedulesValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
    public class DAASCreateInternalTransferScheduleVM
    {
        public TransferFrequency frequency { get; set; }
        public Period period { get; set; }

        [JsonConverter(typeof(DateTimeUnixMillisecondsConverter))]
        public DateTime initialDate { get; set; }

        [JsonConverter(typeof(DateTimeUnixMillisecondsConverter))]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DateTime? finalDate { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? numberOfExecutions { get; set; }
    }
}
