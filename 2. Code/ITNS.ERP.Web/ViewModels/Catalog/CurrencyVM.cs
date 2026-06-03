using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class CurrencyVM : IValidatableObject
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal? ExchangeRate { get; set; }
        public bool Active { get; set; }
        public DateTime? DateUpdate { get; set; }
        public string UpdatedBy { get; set; }

        public CurrencyVM(Currency c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.ExchangeRate = c.ExchangeRate;

            if (c.Modified_Date != null)
                this.DateUpdate = c.Modified_Date;
            else
                this.DateUpdate = c.Created_Date;

        }
        public CurrencyVM() { }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CurrencyVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}