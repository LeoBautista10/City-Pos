using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.VAAS.AccountValidations.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Validations.HeyBanco.VAAS.Account_Holder_Validations
{
    public class VAASCreateAccountValidationsRecipientValidatorVM : AbstractValidator<VAASCreateAccountValidationsRecipientVM>
    {
        public VAASCreateAccountValidationsRecipientValidatorVM()
        {
            RuleFor(x => x.numericalReference)
                .NotEmpty().WithMessage(Resource.Required)
                .MinimumLength(1).WithMessage($"{Resource.MinStringLength} 1")
                .MaximumLength(7).WithMessage($"{Resource.MaxStringLength} 7")
                .Matches("^[0-9]+$").WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.accountNumber)
                .NotEmpty().WithMessage(Resource.Required)
                .MinimumLength(10).WithMessage($"{Resource.MinStringLength} 10")
                .MaximumLength(18).WithMessage($"{Resource.MaxStringLength} 18")
                .Matches("^[0-9]+$").WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.description)
                .NotEmpty().WithMessage(Resource.Required)
                .MinimumLength(1).WithMessage($"{Resource.MinStringLength} 1")
                .MaximumLength(40).WithMessage($"{Resource.MaxStringLength} 40")
                .Matches("^[A-ZÑa-zñ0-9 .!#$%&'()*+-/:;?@_áéíóú¿¡]+$").WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.financialEntityId)
                .NotEmpty().WithMessage(Resource.Required)
                .Length(3).WithMessage($"{Resource.StringLength} 3")
                .Matches("^[0-9]+$").WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.beneficiaryName)
                .NotEmpty().WithMessage(Resource.Required)
                .MinimumLength(3).WithMessage($"{Resource.MinStringLength} 3")
                .MaximumLength(70).WithMessage($"{Resource.MaxStringLength} 70")
                .Matches("^[A-ZÑa-zñ0-9 .!#$%&'()*+-/:;?@_áéíóú¿¡]+$").WithMessage(Resource.TheFieldFormatIsNotValid);

        }

    }
}
