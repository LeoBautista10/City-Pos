using ITNS.ERP.Web.Api.Validations.Inventory;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Inventory
{
    public class InventoryVM : IValidatableObject
    {
        public string RFC { get; set; }
        public List<InventoryItemsVM> Items { get; set; }

        public InventoryVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new InventoryVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new List<string> { item.PropertyName }));


        }
    }
}