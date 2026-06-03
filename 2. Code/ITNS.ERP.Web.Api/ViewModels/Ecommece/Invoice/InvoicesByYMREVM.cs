using ITNS.ERP.Web.Api.Validations.Ecommerce;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels
{
    public class InvoicesByYMREVM : IValidatableObject
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string RFC { get; set; }
        public string Email { get; set; }
      

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new InvoicesByYMREVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new List<string> { item.PropertyName }));


        }
    }
}