using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class AccountTypeVM : IValidatableObject
    {

        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public int? AccountItemTypeId { get; set; }
        public string AccountItemTypeDescription { get; set; }

        public AccountTypeVM(AccountType m)
        {
            this.Id = m.Id;
            this.Code = m.Code;
            this.Name = m.Name;
            this.Description = m.Description;
            this.Active = m.Active;
            this.AccountItemTypeId = m.AccountItemType.Id;
            this.AccountItemTypeDescription = String.Format("{0} | {1}", m.AccountItemType.Code, m.AccountItemType.Description);

        }

        public AccountTypeVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new AccountTypeVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}