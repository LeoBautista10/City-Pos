using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Purchases.Return;

namespace ITNS.ERP.Web.Validations.Purchases.Return
{
    public class ReturnItemVMValidator : AbstractValidator<ReturnItemVM>
    {
        public ReturnItemVMValidator()
        {
            RuleFor(r => r.ArticleId).NotEmpty().WithMessage(Resource.Required).OverridePropertyName("ArticleCode");
            
            RuleFor(r => r.ArticleCode).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.ArticleName).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.UM).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.UnitCost).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.Quantity).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.Received).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.ToReturn).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");

            RuleFor(r => r.Subtotal).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
        }
    }
}