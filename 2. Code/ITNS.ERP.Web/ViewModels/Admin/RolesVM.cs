using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Admin
{
    public class RolesVM : IValidatableObject
    {

        public int? Id { get; set; }
        public string Name { get; set; }
        public bool System { get; set; }
        public Company Company { get; set; }
        public int? CompanyId { get; set; }
        public string Observation { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new RolesVMValidation();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
        public RolesVM()
        { }
        public RolesVM(Roles r)
        { 
            this.Id = r.Id;
            this.Name = r.Name;
            this.System = r.System;
            this.Company = r.Company;
            this.CompanyId = r.CompanyId_FK;
            this.Observation = r.Observation;
        }
    }
}