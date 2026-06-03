using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Sales.Coupons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.Retail
{
    public class RetailCouponVMValidator : AbstractValidator<CouponVM>
    {
        public RetailCouponVMValidator()
        {
            RuleFor(r => r.BranchOfficeId).NotNull().WithMessage(Resource.Required);
         

            When(r => r.Percentage == true, () =>
            {
                RuleFor(r => r.AmountPercentage).NotEmpty().WithMessage(Resource.Required)
                               .GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
            });
            When(r => r.Percentage == false, () =>
            {
                RuleFor(r => r.Amount).NotEmpty().WithMessage(Resource.Required)
                               .GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
            });
        }
        
    }
}