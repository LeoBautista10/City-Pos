using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog.Taxes;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Catalog.Taxes
{
    public class ValueTaxesVM : IValidatableObject
    {
        public int? Id { get; set; }
        public bool Active { get; set; }
        public bool Percentage { get; set; }
        public decimal? Value { get; set; }
        public int TaxId { get; set; }
        public int TaxClassId { get; set; }
        public string TaxName { get; set; }
        public string TaxClassName { get; set; }

        public bool Iva { get; set; }
        public decimal? IvaValue { get; set; }
        public string Label { get; set; }

        public ValueTaxesVM(ValueTaxes vt)
        {
            this.Id = vt.Id;
            this.Active = vt.Active;
            this.Percentage = vt.Percentage;
            this.Iva = vt.Iva;
            this.IvaValue = vt.IvaValue;
            this.Value = vt.Value;
            this.TaxId = vt.TaxesId_FK;
            this.TaxClassId = vt.TaxClassId_FK;
            this.TaxName = string.Format("{0}", vt.Taxes.Name);
            this.TaxClassName = string.Format("{0}", vt.TaxClass.Name);
            this.Iva = vt.Iva;
            this.IvaValue = vt.IvaValue;
            this.Label = vt.Label??"";


        }

        public ValueTaxesVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ValueTaxesVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}