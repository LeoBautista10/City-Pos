using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class LegendInvoiceVM : GenericCatalogVM, IValidatableObject
    {
        public string TaxProvision { get; set; }//DisposicionFiscal
        public string Rule { get; set; }//Norma

        public LegendInvoiceVM(Model.LegendInvoice l)
        {
            this.Id = l.Id;
            this.Code = l.Code;
            this.Name = l.Name;
            this.Description = l.Description;
            this.TaxProvision = l.TaxProvision;
            this.Rule = l.Rule;
            this.Active = l.Active;
            
        }

        public LegendInvoiceVM()
        {
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new LegendInvoiceVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));

        }
    }
}