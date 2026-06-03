using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class BranchTypeVM:GenericCatalogVM
    {
        public bool NeedPriceList { get; set; }
        public BranchTypeVM(BranchType type)
        {
            this.Id = type.Id;
            this.Active = type.Active;
            this.Name = type.Name;
            this.Code = type.Code;
            this.Description = type.Description;
            this.NeedPriceList = type.NeedPriceList;
        }

        public BranchTypeVM() { }

        public new IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new BranchTypeVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}