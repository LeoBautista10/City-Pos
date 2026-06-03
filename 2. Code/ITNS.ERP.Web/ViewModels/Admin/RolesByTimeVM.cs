using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Admin
{
    public class RolesByTimeVM:IValidatableObject
    {

        public int? Id { get; set; }
        public int? RolesId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public RolesByTimeVM(RolesByTime RBT)
        {
            this.Id = RBT.Id;
            this.RolesId = RBT.RolesId_Fk;
            this.Name = RBT.Roles.Name;
            this.Description = RBT.Description;
            this.Active = RBT.Active;
            this.StartTime = RBT.StartTime;
            this.EndTime = RBT.EndTime;
        }
        public RolesByTimeVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new RolesByTimeVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}