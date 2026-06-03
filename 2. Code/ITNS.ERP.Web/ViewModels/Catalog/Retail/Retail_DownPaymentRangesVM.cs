using ITNS.ERP.Web.Validations.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Retail
{
    public class Retail_DownPaymentRangesVM: IValidatableObject
    {
        public int? Id { get; set; }
        public decimal Min { get; set; }
        public decimal Max { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        public DateTime CreateDate { get; set; }

        public Retail_DownPaymentRangesVM(Model.Retail_DownPaymentRanges r)
        {
            this.Id = r.Id;
            this.Min = r.Min;
            this.Max = r.Max;
            this.Description = r.Description;
            this.Active = r.Active;
            this.CreateDate = r.Created_Date;
        }
        public Retail_DownPaymentRangesVM()
        {

        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {

            return new Retail_DownPaymentRangesVMValidations()
                                                 .Validate(this)
                                                 .Errors
                                                 .Select(item =>new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));

        }
    }
}