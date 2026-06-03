using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.Manifiesto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.Manifiesto
{
    public class CustomerDiscountsVMValidator: AbstractValidator<CustomerDiscountsVM>
    {
        public CustomerDiscountsVMValidator()
        {
            RuleFor(r => r.Cat_CustomerId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ApplyTo).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required)
                                .MaximumLength( 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.ItemsDiscount).NotEmpty().WithMessage(Resource.Required);

            RuleForEach(r => r.ItemsDiscount).SetValidator(new CustomerDiscountItemsVMValidator());

        }
    }
    
}