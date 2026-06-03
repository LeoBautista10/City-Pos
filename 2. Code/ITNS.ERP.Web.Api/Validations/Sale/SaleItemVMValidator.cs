using FluentValidation;
using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Validations.Sale
{
    public class SaleItemVMValidator : AbstractValidator<ViewModels.Sale.SaleItemVM>
    {
        public SaleItemVMValidator()
        {
            RuleFor(r => r.ArticleSKU).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ArticleSKU).MaximumLength(20).WithMessage(Resource.MaxStringLength + " 20");
            RuleFor(r => r.Description).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");
            RuleFor(r => r.UMCode).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Amount).NotNull() .WithMessage(Resource.Required);
            RuleFor(r => r.Amount).GreaterThan(0).WithMessage(Resource.GreaterThan+" 0");
            RuleFor(r => r.UnitPrice).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.UnitPrice).GreaterThan(1).WithMessage(Resource.GreaterThan + " 0");
            RuleFor(r => r.IDZoho).MaximumLength(19).WithMessage(Resource.MaxStringLength + " 19");

        }
    }
}