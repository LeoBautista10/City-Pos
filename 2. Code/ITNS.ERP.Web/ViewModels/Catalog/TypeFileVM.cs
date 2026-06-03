using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class TypeFileVM :GenericCatalogVM, IValidatableObject
    {
        
        public bool SendEmail { get; set; }
        public string Emails { get; set; }
        
        

        public TypeFileVM(TypeFile TF)
        {
            this.Id = TF.Id;
            this.Code = TF.Code;
            this.Name = TF.Name;
            this.SendEmail = TF.SendEmail;
            this.Emails = TF.Emails;
            this.Description = TF.Description;
            this.Active = TF.Active;
        }
        public TypeFileVM()
        {

        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new TypeFileVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}