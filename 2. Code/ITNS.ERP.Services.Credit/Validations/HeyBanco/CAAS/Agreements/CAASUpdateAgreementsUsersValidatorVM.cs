using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.CAAS.Agreements.Update;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Validations.HeyBanco.CAAS.Agreements
{
    public class CAASUpdateAgreementsUsersValidatorVM : AbstractValidator<CAASUpdateAgreementsUsersVM>
    {
        public CAASUpdateAgreementsUsersValidatorVM()
        {
            RuleFor(x => x.userId)
                .NotEmpty().WithMessage(Resource.Required);

            RuleFor(x => x.alias)
                 .NotEmpty().WithMessage(Resource.Required)
                .MinimumLength(3).WithMessage($"{Resource.MinStringLength} 3")
                .MaximumLength(50).WithMessage($"{Resource.MaxStringLength} 50")
                .Matches("^[A-ZÑa-zñ0-9 .!#$%&'()*-/:;?@_áéíóú¿¡]+$").WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.email)
                 .NotEmpty().WithMessage(Resource.Required)
                 .MinimumLength(15).WithMessage($"{Resource.MinStringLength} 15")
                 .MaximumLength(50).WithMessage($"{Resource.MaxStringLength} 50")
                 .Matches(@"^[a-zA-Z0-9_-]+(?:\.[a-zA-Z0-9_-]+)*@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?\.)+[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?$").WithMessage(Resource.TheFieldFormatIsNotValid);
        }

    }
}
