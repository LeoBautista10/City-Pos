using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Services;
using ITNS.ERP.Web.Validations.Catalog.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Services
{
    public class QuestionsVM:GenericCatalogVM,IValidatableObject
    {
        public TypeAnswer? TyepAnswer { get; set; }

        public QuestionsVM(Questions t)
        {
            this.Id = t.Id;
            this.Code = t.Code;
            this.Name = t.Name;
            this.Description = t.Description;
            this.Active = t.Active;
            this.TyepAnswer = t.TypeAnswer;
        }

        public QuestionsVM() { }
        public new IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new QuestionsVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}