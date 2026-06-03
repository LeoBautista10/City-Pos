using ITNS.ERP.Web.Api.Validations.Ecommerce;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale.Ecommerce
{
    public class POSVM: IValidatableObject
    {
        public string TransacctionId { get; set; }
        public string BranchOffice_Code { get; set; }
       

        
        public string NameCustomer { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public decimal Latitud { get; set; }
        public decimal Longitud { get; set; }
        public string PostalCode { get; set; }
        public string TrackinNumber { get; set; }
        public List<Items> Items { get; set; }
        public List<PaymentMethods> PaymentMethods { get; set; }
        public POSVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new EcommerceSaleVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new List<string> { item.PropertyName }));
        }
    }
}