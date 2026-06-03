using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.Manifiesto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.Manifiesto
{
    public class CustomerDiscountItemsVMValidator : AbstractValidator<CustomerDiscountItemsVM>
    {
        public CustomerDiscountItemsVMValidator()
        {
            RuleFor(r => r.Cat_DiscountId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Value).NotNull().WithMessage(Resource.Required)
                .GreaterThan(0).WithMessage(Resource.GreaterThan + "{GreaterThan}");
        }
    }
    
}