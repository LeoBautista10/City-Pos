using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class CompanyDevicesVM: IValidatableObject
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public bool IsItInputOrOutput { get; set; }//Input=true OutPut=false
        public string Description { get; set; }
        public bool Active { get; set; }

        public string Serial { get; set; }
        public int? BankId { get; set; }
        public int? TypeDevicesId { get; set; }

        public CompanyDevicesVM(Model.CompanyDevices d) {
            this.Id = d.Id;
            this.Name = d.Name;
            this.Code = d.Code;
            this.IsItInputOrOutput = d.IsItInputOrOutput;
            this.Description = d.Description;
            this.Active = d.Active;
            this.Serial = d.Serial;
            this.BankId = d.Bk_BankId_FK;
            this.TypeDevicesId = d.TypeDevicesId_FK;

        }
        public CompanyDevicesVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new DevicesVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}