using FluentValidation;
using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Validations.Inventory
{
    public class InventoryVMValidator: AbstractValidator<ViewModels.Inventory.InventoryVM>
    {
        public InventoryVMValidator()
        {
            RuleFor(a => a.RFC).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.RFC).MaximumLength(15).WithMessage(Resource.MaxStringLength+" 15");


            RuleFor(r => r.Items).NotNull().WithMessage(Resource.AddAtLeastOneArticle);
            RuleForEach(c => c.Items).SetValidator(new InventoryItemsVMValidator());
        }
        
    }
}