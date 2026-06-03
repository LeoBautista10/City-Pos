using ITNS.ERP.Web.Validations.Catalog.Ecommerce;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class Ecommerce_Cat_ThirdGroupVM : GenericCatalogVM, IValidatableObject
    {
        public int? GroupId { get; set; }
        public int? SubGroupId { get; set; }
        public string SubGroup { get; set; }
        public string Group { get; set; }

        public Ecommerce_Cat_ThirdGroupVM(Model.Ecommerce_Cat_ThirdGroup s)
        {
            this.Id = s.Id;
            this.Code = s.Code;
            this.Name = s.Name;
            this.Active = s.Active;
            this.Description = s.Description;
            this.GroupId = s.Ecommerce_Cat_SubGroup.Ecommerce_Cat_GroupId_FK;
            this.SubGroupId = s.Ecommerce_Cat_SubGroupId_FK;
            this.SubGroup = string.Format("{0} | {1}", s.Ecommerce_Cat_SubGroup.Code, s.Ecommerce_Cat_SubGroup.Name);
            this.Group = string.Format("{0} | {1}", s.Ecommerce_Cat_SubGroup.Ecommerce_Cat_Group.Code, s.Ecommerce_Cat_SubGroup.Ecommerce_Cat_Group.Name);
          
        }

        public Ecommerce_Cat_ThirdGroupVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new Ecommerce_Cat_ThirdGroupVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}