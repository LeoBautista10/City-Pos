using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;


namespace ITNS.ERP.Web.Validations.Catalog
{
    public class PolicyProcessTypeVMValidator : AbstractValidator<PolicyProcessTypeVM>
    {
        public PolicyProcessTypeVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty()
                .WithMessage(Resource.CodeRequired);

            RuleFor(r => r.Description).NotEmpty()
                .WithMessage(Resource.NameRequired);
            RuleFor(r => r.Description).Length(0, 120)
                .WithMessage(Resource.MaxStringLength + "120");


        }
    }
}