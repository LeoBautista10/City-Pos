using ITNS.ERP.Web.Validations.Catalog.Ecommerce;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class EcommerceCatSubGroupVM : GenericCatalogVM, IValidatableObject
    {
        public int? GroupId { get; set; }
        public string Group { get; set; }
        public EcommerceCatSubGroupVM(Model.Ecommerce_Cat_SubGroup s)
        {
            this.Id = s.Id;
            this.Code = s.Code;
            this.Name = s.Name;
            this.Active = s.Active;
            this.Description = s.Description;
            this.GroupId = s.Ecommerce_Cat_GroupId_FK;
            this.Group = string.Format("{0} | {1}", s.Ecommerce_Cat_Group.Code, s.Ecommerce_Cat_Group.Name);
        }
        public EcommerceCatSubGroupVM() { }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new EcommerceCatSubGroupVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}