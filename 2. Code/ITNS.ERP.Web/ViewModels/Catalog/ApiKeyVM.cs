using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class ApiKeyVM
    {

        public int? Id { get; set; }
        public string Key { get; set; }
        public bool Active { get; set; }
        public string KeyMasked { get; set; }
        public string Description { get; set; }
        

        public ApiKeyVM(ApiKey m)
        {
            this.Id = m.Id;
            this.Description = m.Description;
            this.KeyMasked = string.Format("{0}***************{1}", m.Key.Substring(0, 4), m.Key.Substring((m.Key.Length-3),3));
            this.Active = m.Active;

        }
        public ApiKeyVM() { }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ApiKeyVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}