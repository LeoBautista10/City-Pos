using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Purchases.PurchaseOrders
{
    public class PurchaseDirectItemVMValidator : AbstractValidator<PurchaseDirectItemVM>
    {
        public PurchaseDirectItemVMValidator() 
        {
            RuleFor(r => r.ArticleId).NotEmpty().WithMessage(Resource.Required);

            When(r => r.ProductService == false, () => {
                RuleFor(r => r.Description).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Description).MaximumLength(1200).WithMessage(Resource.MaxStringLength + " 1200");
            });


            RuleFor(r => r.Quantity).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Quantity).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
            RuleFor(r => r.UnitCost).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.UnitCost).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
            RuleFor(r => r.Observations).MaximumLength(300).WithMessage(Resource.MaxStringLength+" 300");

            RuleFor(r => r.UnitOfMeasureId).NotEmpty().WithMessage(Resource.Required);
        }
    }
}