using ITNS.ERP.Services.Credit.Validations.HeyBanco.DAAS.Internal_Transfers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Internal_Transfers.Create
{
    public class DAASCreateInternalTransferVM : IValidatableObject
    {
        public string issuerAccountNumber { get; set; }
        public string recipientAccountId { get; set; }
        public decimal amount { get; set; }
        public string transferDescription { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new DAASCreateInternalTransferValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}
