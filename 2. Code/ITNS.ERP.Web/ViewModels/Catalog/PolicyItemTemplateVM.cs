using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class PolicyItemTemplateVM : IValidatableObject
    {
        public int Id { get; set; }
        public int Pol_PolicyTemplateId_FK { get; set; }
        public int Cat_AccountId_FK { get; set; }
        public decimal Percent { get; set; }
        public int Type { get; set; }

        public string AccountString { get; set; }
        public string AccountDescription { get; set; }

        public PolicyItemTemplateVM(PolicyItemTemplate m)
        {
            this.Id = m.Id;
            this.Cat_AccountId_FK = m.Cat_AccountId_FK;
            this.Pol_PolicyTemplateId_FK = m.Pol_PolicyTemplateId_FK;
            this.Percent = m.Percent;
            this.Type = m.Type;
            this.AccountString = string.Format("{0}-{1}-{2}"
                               , m.Account.Position1
                               , m.Account.Position2
                               , m.Account.Position3
                               );
            this.AccountDescription = this.AccountString  + " | " + m.Account.Description;


        }

        public PolicyItemTemplateVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new PolicyItemTemplateVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}