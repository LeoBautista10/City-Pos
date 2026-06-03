using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Admin.CI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Admin.CI
{
    public class ItemSellerCenterVMValidator : AbstractValidator<ItemSellerCenterVM>
    {
        public ItemSellerCenterVMValidator()
        {
            RuleFor(r => r.SellerCenterId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ItemId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.SKU).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.SKU).MaximumLength(250).WithMessage(Resource.MaxStringLength+" 250");

            RuleFor(r => r.Price).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Price).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");

            RuleFor(r => r.Description).MaximumLength(250).WithMessage(Resource.MaxStringLength + " 500");
        }
    }
}