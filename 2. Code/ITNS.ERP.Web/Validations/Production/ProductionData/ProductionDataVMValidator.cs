using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Production.ProductionData;

namespace ITNS.ERP.Web.Validations.Production.ProductionData
{
    public class ProductionDataVMValidator : AbstractValidator<ProductionDataVM>
    {
        public ProductionDataVMValidator()
        {
            RuleFor(a => a.Project).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Project).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(a => a.ArticleId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(a => a.MonthlyAmount).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.MonthlyAmount).GreaterThan(0).WithMessage(Resource.GreaterThan + ": 0");

            RuleFor(a => a.StandardPack).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.StandardPack).GreaterThan(0).WithMessage(Resource.GreaterThan + ": 0");


            RuleFor(a => a.CustomerId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(a => a.CustomerPartNumber).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CustomerPartNumber).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(a => a.Seller).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Machine).Must(r => r != null).WithMessage(Resource.ProductionDataError3).OverridePropertyName("");
            RuleForEach(c => c.Machine).SetValidator(new ProductionDataMachineVMValidator());

            RuleFor(r => r.Article).Must(r => r != null).WithMessage(Resource.ProductionDataError4).OverridePropertyName("");
            RuleForEach(c => c.Article).SetValidator(new ProductionDataArticleVMValidator());
        }
    }
}