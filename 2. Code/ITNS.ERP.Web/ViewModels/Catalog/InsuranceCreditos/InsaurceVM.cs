using ITNS.ERP.Web.Validations.Catalog.Insaurce;
using ITNS.ERP.Web.Validations.Catalog.SpecialOffers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Insaurce
{
    public class InsaurceVM : IValidatableObject
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; } = true;
        public decimal RangePrice1 { get; set; }
        public decimal RangePrice2 { get; set; }

        public decimal PayYear { get; set; }
        public decimal PayMonth { get; set; }
        public decimal PayWeek { get; set; }
        public InsaurceVM() { }

        public InsaurceVM(Model.Insaurce I)
        {
            this.Id = I.Id;
            this.Name = I.Name;
            this.Description = I.Description;
            this.Active = I.Active;
            this.RangePrice1 = I.RangePrice1;
            this.RangePrice2 = I.RangePrice2;
            this.PayYear = I.PayYear;
            this.PayMonth = I.PayMonth;
            this.PayWeek = I.PayWeek;
        }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            return new InsaurceVMValidator()
                                                 .Validate(this)
                                                 .Errors
                                                 .Select(item =>
                                                                new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })
                                                          );
        }
    }
}