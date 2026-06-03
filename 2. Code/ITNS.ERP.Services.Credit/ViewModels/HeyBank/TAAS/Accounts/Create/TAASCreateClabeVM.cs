using ITNS.ERP.Services.Credit.Validations.HeyBanco.TAAS.Accounts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.TAAS.Accounts.Create
{
    public class TAASCreateClabeVM : IValidatableObject
    {
        public string clientUserId { get; set; }
        public int taxActivityId { get; set; }
        public string name { get; set; }
        public string lastName { get; set; }
        //public string rfc { get; set; }
        public string email { get; set; }
        public string alias { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new TAASCreateClabeValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}
