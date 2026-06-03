using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using System.Web;
using System.ComponentModel.DataAnnotations;
using ITNS.ERP.Web.Api.Validations.Ecommerce;

namespace ITNS.ERP.Web.Api.ViewModels
{
    public class POSInvoiceDataVM:IValidatableObject
    {

        public int POSId { get; set; }
        public int? CustomerId { get; set; }
        public string NameCustomer { get; set; }
        public string RFC { get; set; }
        public string Email { get; set; }
        //public string Phone { get; set; }
        public string PostalCode { get; set; }

        public int? SAT_UseOfCfdiId { get; set; }
        public int? SAT_TaxRegimeId { get; set; }
        //public int? SAT_PaymentMethodId { get; set; }
        //public int? SAT_WayToPayId { get; set; }
        [JsonIgnore]
        public CustomerBillToVM CustomerBillToVM { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new POSInvoiceDataVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new List<string> { item.PropertyName }));


        }

    }
}