using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class ArticlePriceVMValidator : AbstractValidator<ArticlePriceVM>
    {
        public ArticlePriceVMValidator()
        {
            When(m => m.Active, () => {
                RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

                RuleFor(r => r.CurrencyId).NotEmpty().WithMessage(Resource.Required);

                RuleFor(r => r.Price).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Price).GreaterThan(0).WithMessage(Resource.GreaterThanZero);
            });
        }
    }
}