using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class PriorityVM
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }
        public bool Active { get; set; }
        public PriorityVM() { }
        public PriorityVM(Priority p)
        {
            this.Id = p.Id;
            this.Name = p.Name;
            this.Level = p.Level;
            this.Active = p.Active;
        }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new PriorityVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}