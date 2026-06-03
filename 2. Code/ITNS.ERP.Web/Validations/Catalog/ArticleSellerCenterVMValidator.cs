using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class ArticleSellerCenterVMValidator : AbstractValidator<ArticleSellerCenterVM>
    {
        public ArticleSellerCenterVMValidator()
        {


            RuleFor(r => r.Active).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.SKU).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.SKU).MaximumLength(250).WithMessage(Resource.MaxStringLength + "250");
            RuleFor(r => r.SellerCenterId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Price).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Price).GreaterThan(0).WithMessage(Resource.GreaterThanZero);
            RuleFor(r => r.Description).MaximumLength(500).WithMessage(Resource.MaxStringLength + "500");

        }
    }
}