using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Admin
{
    public class ParameterVM : IValidatableObject
    {
        public int Id { get; set; }
        public string Category { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Encrypt { get; set; }
        public string Value { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModificationDate { get; set; }


        public ParameterVM(Parameter p)
        {
            this.Id = p.Id;
            this.Category = p.Category;
            this.Name = p.Name;
            this.Description = p.Description;
            this.Encrypt = p.Encrypt;
            if (p.Encrypt)
                this.Value = "";
            else
                this.Value = p.Value;

            if (p.Modified_User != null)
            {
                this.ModifiedBy = p.ModifiedUser.FullName;
                this.ModificationDate = p.Modified_Date.Value;
            }   
            else
            {
                this.ModifiedBy = p.CreatedUser.FullName;
                this.ModificationDate = p.Created_Date;
            }   
        }

        public ParameterVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ParameterVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}