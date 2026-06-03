using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;
using FluentValidation;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class MaterialDataMaterialVMValidator : AbstractValidator<MaterialDataMaterialVM>
    {
        public MaterialDataMaterialVMValidator()
        {
            RuleFor(r => r.Material).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Material).MaximumLength(120).WithMessage(Resource.MaxStringLength + "120");
        }
    }
}