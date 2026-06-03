using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class GeneralAccountVM : IValidatableObject
    {
        public int GeneralAccountId { get; set; }
        public string Name { get; set; }
        public string Group { get; set; }
        public int? AccountId { get; set; }
        public int? NewAccountId { get; set; }


        public GeneralAccountVM(GeneralAccount ga, IEnumerable<CompanyGeneralAccount> cga)
        {
            this.GeneralAccountId = ga.Id;
            this.Name = ga.Name;
            this.Group = ga.Group;

            if (cga.Count() > 0)
            {
                var Account = cga.FirstOrDefault(a => a.Sys_GeneralAccountId_FK == ga.Id);
                if (Account != null)
                    this.AccountId = Account.Cat_AccountId_FK;
            }
        }

        public GeneralAccountVM(GeneralAccount ga)
        {
            this.GeneralAccountId = ga.Id;
            this.Name = ga.Name;
            this.Group = ga.Group;
        }

        public GeneralAccountVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new GeneralAccountVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}