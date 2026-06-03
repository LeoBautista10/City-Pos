using ITNS.ERP.Web.Validations.Finance;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance
{
    public class AwaitingRequestsVM: IValidatableObject
    {
        public List<AwaitingRequestsItemsVM> Lst_Items { get; set; }
        public string Comments { get; set; }

        public AwaitingRequestsVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new AwaitingRequestsVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}