using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.TAAS.Accounts.Update;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Validations.HeyBanco.TAAS.Accounts
{
    public class TAASUpdateValidatorClabeVM : AbstractValidator<TAASUpdateClabeVM>
    {
        public TAASUpdateValidatorClabeVM()
        {
            RuleFor(x => x.accountId)
                .NotEmpty().WithMessage(Resource.Required)
                .Matches("^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$")
                .WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.alias)
                .NotEmpty().WithMessage(Resource.Required)
                .MinimumLength(3).WithMessage(Resource.MinStringLength)
                .MaximumLength(50).WithMessage(Resource.MaxStringLength)
                .Matches("^[A-ZÑa-zñ0-9 ]+$").WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.email)
                .MinimumLength(10).WithMessage($"{Resource.MinStringLength} 10")
                .MaximumLength(150).WithMessage($"{Resource.MaxStringLength} 150")
                .Matches(@"^[a-zA-Z0-9_-]+(?:\.[a-zA-Z0-9_-]+)*@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?\.)+[a-zA-Z0-9]{2,7}(?:[a-zA-Z0-9-]*[a-zA-Z0-9])?$")
                .WithMessage(Resource.TheFieldFormatIsNotValid);

        }
    }
}
