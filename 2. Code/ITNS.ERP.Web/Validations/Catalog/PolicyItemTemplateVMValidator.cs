using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;


namespace ITNS.ERP.Web.Validations.Catalog
{
    public class PolicyItemTemplateVMValidator : AbstractValidator<PolicyItemTemplateVM>
    {
        public PolicyItemTemplateVMValidator()
        {
            RuleFor(r => r.Percent).NotEmpty()
                .WithMessage(Resource.CodeRequired);
            RuleFor(r => r.Type).NotEmpty()
                .WithMessage(Resource.CodeRequired);

        }
    }
}