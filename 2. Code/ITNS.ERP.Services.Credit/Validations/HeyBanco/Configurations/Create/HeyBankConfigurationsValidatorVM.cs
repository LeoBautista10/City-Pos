using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.Configuration.Create;

namespace ITNS.ERP.Services.Credit.Validations.HeyBanco.Configurations.Create
{
    public class HeyBankConfigurationsValidatorVM : AbstractValidator<HeyBankConfigurationsCreateVM>
    {
        public HeyBankConfigurationsValidatorVM()
        {
            RuleFor(x => x.email)
            .NotEmpty().WithMessage(Resource.Required)
            .Matches(@"^[A-Za-z0-9._%'-]+@(?!\b(regional|banregio|hey|heybanco|hotmail|outlook|yahoo|gmail)\b)[A-Za-z0-9.-]+\.[a-zA-Z]{2,4}$")
            .WithMessage(Resource.EmailInvalid);

        }
    }
}
