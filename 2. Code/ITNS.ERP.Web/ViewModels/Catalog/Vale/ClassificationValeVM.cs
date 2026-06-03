using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class ClassificationValeVM: GenericCatalogVM, IValidatableObject
    {
        public int? GroupValeId_FK { get; set; }
        public string GroupVale { get; set; }
        public ClassificationValeVM(Model.ClassificationVale cv)
        {
            this.Id = cv.Id;
            this.Code = cv.Code;
            this.Name = cv.Name;
            this.Description = cv.Description;
            this.Active = cv.Active;
            this.GroupValeId_FK = cv.Cat_GroupValeId_FK;
            this.GroupVale = cv.GroupVale.Name;
        }
        public ClassificationValeVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ClassificationValeVMValidatorr();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}