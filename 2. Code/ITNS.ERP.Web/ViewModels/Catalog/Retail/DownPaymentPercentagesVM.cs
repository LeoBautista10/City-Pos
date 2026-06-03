using ITNS.ERP.Web.Validations.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Retail
{
    public class DownPaymentPercentagesVM: IValidatableObject
    {
     
        public int? GroupId { get; set; }
        public string Group { get; set; }
        public decimal? Percentage { get; set; }
        public int? Days { get; set; }
        public string Description { get; set; }

        public  DownPaymentPercentagesVM(Model.RetailDownPaymentPercentages p)
        {
            
            this.GroupId = p.Cat_GroupId_FK;
            this.Group = p.Group.Name;
            this.Percentage= p.Percentage;
            this.Days = p.Days;
            this.Description = p.Description;

        }

        public DownPaymentPercentagesVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new DownPaymentPercentagesVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
        
    }
}