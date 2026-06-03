using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Sales;

namespace ITNS.ERP.Web.Validations.Sales
{
    public class SaleProjectItemVMValidator : AbstractValidator<SaleProjectItemVM>
    {
        public SaleProjectItemVMValidator()
        {
            RuleFor(r => r.ConcepId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Index).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Index).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");

            When(r => r.ArticlefromCatalog == true, () => {
                RuleFor(r => r.ArticleId).NotEmpty().WithMessage(Resource.Required);
            });

            When(r => r.ArticlefromCatalog == false, () => {
                RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Name).Length(0, 1500).WithMessage(Resource.MaxStringLength + "1500");
            });

            

            RuleFor(r => r.UnitOfMeasureId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Quantity).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Quantity).GreaterThan(0).WithMessage(Resource.GreaterThanZero);

            RuleFor(r => r.UnitPrice).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.UnitPrice).GreaterThan(0).WithMessage(Resource.GreaterThanZero);

            RuleFor(r => r.SubTotal).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.SubTotal).GreaterThan(0).WithMessage(Resource.GreaterThanZero);
        }
    }
}