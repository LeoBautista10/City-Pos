using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Finance;


namespace ITNS.ERP.Web.Validations.Finance
{
    public class FinancialParameterVMValidator : AbstractValidator<FinancialParameterVM>
    {
        public FinancialParameterVMValidator()
        {
            RuleFor(r => r.Param1).NotEmpty()
                .WithMessage(Resource.Required);

            RuleFor(r => r.Param2).NotEmpty()
                .WithMessage(Resource.Required);

            RuleFor(r => r.Param3).NotEmpty()
                .WithMessage(Resource.Required);

            RuleFor(r => r.Param4).NotEmpty()
                .WithMessage(Resource.Required);

            RuleFor(r => r.Param5).NotEmpty()
                .WithMessage(Resource.Required);

            RuleFor(r => r.Param6).NotEmpty()
                .WithMessage(Resource.Required);
        }
    }
}