using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Production.ProductionData;

namespace ITNS.ERP.Web.Validations.Production.ProductionData
{
    public class ProductionDataArticleVMValidator : AbstractValidator<ProductionDataArticleVM>
    {
        public ProductionDataArticleVMValidator()
        {
            RuleFor(a => a.Article).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.ArticleId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(a => a.Provider).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.ProviderId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(a => a.Quantity).NotEmpty().WithMessage(Resource.Required);
        }
    }
}