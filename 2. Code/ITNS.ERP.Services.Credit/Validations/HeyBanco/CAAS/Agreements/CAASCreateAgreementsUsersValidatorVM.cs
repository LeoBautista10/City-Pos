using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.CAAS.Agreements.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Validations.HeyBanco.CAAS.Agreements
{
    public class CAASCreateAgreementsUsersValidatorVM : AbstractValidator<CAASCreateAgreementsUsersVM>
    {
        public CAASCreateAgreementsUsersValidatorVM()
        {

            RuleFor(x => x.fullName)
                .NotEmpty().WithMessage(Resource.Required)
                .MinimumLength(10).WithMessage($"{Resource.MinStringLength} 10")
                .MaximumLength(50).WithMessage($"{Resource.MaxStringLength} 50")
                .Matches("^[A-ZÑa-zñ0-9 .!#$%&'()*-/:;?@_áéíóú¿¡]+$").WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.alias) //No requerido
                .MinimumLength(3).WithMessage($"{Resource.MinStringLength} 3")
                .MaximumLength(50).WithMessage($"{Resource.MaxStringLength} 50")
                .Matches("^[A-ZÑa-zñ0-9 .!#$%&'()*-/:;?@_áéíóú¿¡]+$").WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.rfc)
                .NotEmpty().WithMessage(Resource.Required)
                .MaximumLength(13).WithMessage($"{Resource.MaxStringLength} 13")
                .WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.accountNumber)
                .NotEmpty().WithMessage(Resource.Required)
                .MinimumLength(12).WithMessage($"{Resource.MinStringLength} 12")
                .MaximumLength(18).WithMessage($"{Resource.MaxStringLength} 18")
                .Matches("^([0-9]{12}|[0-9]{16}|[0-9]{18})$").WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.accountType)
                .NotEmpty().WithMessage(Resource.Required);


            RuleFor(x => x.email)
                 .NotEmpty().WithMessage(Resource.Required)
                 .MinimumLength(15).WithMessage($"{Resource.MinStringLength} 15")
                 .MaximumLength(50).WithMessage($"{Resource.MaxStringLength} 50")
                 .Matches(@"^[a-zA-Z0-9_-]+(?:\.[a-zA-Z0-9_-]+)*@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?\.)+[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?$").WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.minimumAmount)
            .NotEmpty().WithMessage(Resource.Required)
            .GreaterThanOrEqualTo(0.01m).WithMessage($"{Resource.MinDecimalValue} 0.01");


            RuleFor(x => x.maximumAmount)
            .NotEmpty().WithMessage(Resource.Required)
            .GreaterThanOrEqualTo(2).WithMessage($"{Resource.MinDecimalValue} 2")
            .LessThanOrEqualTo(50000).WithMessage($"{Resource.MaxDecimalValue} 50000");


        }

    }
}
