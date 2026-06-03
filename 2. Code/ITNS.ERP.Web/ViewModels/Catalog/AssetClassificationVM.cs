using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;


namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class AssetClassificationVM : CommonCat, IValidatableObject
    { 
        public int? Month { get; set; }
        public AssetClassificationVM(AssetClassification i)
        {
            this.Id = i.Id;
            this.Code = i.Code;
            this.Name = i.Name;
            this.Active = i.Active; 
            this.Description = i.Description;
            this.Month = i.Month;
        }

        public AssetClassificationVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new AssetClassificationVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}