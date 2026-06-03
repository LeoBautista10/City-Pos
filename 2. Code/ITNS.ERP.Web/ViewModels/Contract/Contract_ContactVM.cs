using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Web.ViewModels.Contract;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Contract
{
    public class Contract_ContactVM : IValidatableObject
    {
        public int? Id { get; set; }
        public int ContractId_FK { get; set; }
        public string Phone { get; set; }
        public string Name { get; set; }
        public string Emails { get; set; }
        public int? ContractId { get; set; }

        public Contract_ContactVM(Contract_Contact cc)
        {
            this.Id = cc.Id;
            this.ContractId_FK = cc.ContractId_FK;
            this.Phone = cc.Phone;
            this.Name = cc.Name;
            this.Emails = cc.Emails;
        }
        public Contract_ContactVM()
        {
                
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new Contract_ContactVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
    


}