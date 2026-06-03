using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class ArticleAgreementVMValidator : AbstractValidator<ArticleAgreementVM>
    {
        public ArticleAgreementVMValidator()
        {
            RuleFor(r => r.ProviderId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.CurrencyId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Cost).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Cost).GreaterThan(0).WithMessage(Resource.GreaterThanZero);

            //RuleFor(r => r.Expire).NotEmpty().WithMessage(Resource.Required);

            When(m => m.Expire, () => {
            RuleFor(r => r.StartDate).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.EndDate).NotEmpty().WithMessage(Resource.Required);

                When(m => m.StartDate != null && m.EndDate != null, () => {
                    RuleFor(r => r.EndDate).GreaterThan(m => m.StartDate).WithMessage(Resource.ArticleError1);
                });
            });

            //RuleFor(r => r.Active).NotEmpty().WithMessage(Resource.Required);
        }
    }
}