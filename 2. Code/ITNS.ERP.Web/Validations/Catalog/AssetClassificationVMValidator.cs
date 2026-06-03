using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class AssetClassificationVMValidator : AbstractValidator<AssetClassificationVM>
    {
        public AssetClassificationVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).Length(0, 3).WithMessage(Resource.MaxStringLength + " 3");
            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + " 120");
            RuleFor(m => m.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");

        }
    }
}