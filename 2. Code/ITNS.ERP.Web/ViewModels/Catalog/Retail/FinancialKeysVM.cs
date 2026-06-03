using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Validations.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Retail
{
    public class FinancialKeysVM: IValidatableObject
    {
        public int? Id { get; set; }
        public FinancialCompanies Financial { get; set; }
        public string Financial_text { get; set; }
        public string Credential { get; set; }
        public string CredentialId { get; set; }
        public bool Active { get; set; }

        public FinancialKeysVM(Model.Retail_FinancialKeys m)
        {
            this.Id = m.Id;
            this.Financial = m.Financial;
            this.Financial_text = m.Financial.GetDisplayName();
            this.Credential = m.Credential;
            this.CredentialId = m.CredentialId;
            this.Active = m.Active;


        }

        public FinancialKeysVM()
        {

        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new FinancialKeysVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}