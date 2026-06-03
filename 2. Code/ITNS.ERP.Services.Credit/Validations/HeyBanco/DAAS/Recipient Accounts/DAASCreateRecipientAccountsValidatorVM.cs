using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Recipient_Accounts.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Validations.HeyBanco.DAAS.Recipient_Accounts
{
    public class DAASCreateRecipientAccountsValidatorVM : AbstractValidator<DAASCreateRecipientAccountsRecipientVM>
    {
        public DAASCreateRecipientAccountsValidatorVM()
        {

            RuleFor(x => x.accountNumber)
                .NotEmpty().WithMessage(Resource.Required)
                .MinimumLength(10).WithMessage($"{Resource.MinStringLength} 10")
                .MaximumLength(18).WithMessage($"{Resource.MaxStringLength} 18")
                .Matches("^[0-9]+$").WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.financialEntityId)
                .NotEmpty().WithMessage(Resource.Required)
                .Length(3).WithMessage($"{Resource.StringLength} 3")
                .Matches("^[0-9]+$").WithMessage(Resource.TheFieldFormatIsNotValid);


            RuleFor(x => x.beneficiaryName)
                .NotEmpty().WithMessage(Resource.Required)
                .MinimumLength(3).WithMessage($"{Resource.MinStringLength} 3")
                .MaximumLength(70).WithMessage($"{Resource.MaxStringLength} 70")
                .Matches("^[A-ZÑa-zñ0-9 .!#$%&'()*+-/:;?@_áéíóú¿¡]+$").WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.alias)
                .NotEmpty().WithMessage(Resource.Required)
                .MinimumLength(3).WithMessage($"{Resource.MinStringLength} 3")
                .MaximumLength(50).WithMessage($"{Resource.MaxStringLength} 50")
                .Matches("^[A-ZÑa-zñ0-9 .!#$%&'()*+\\-/:;?@_áéíóú¿¡]+$").WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.beneficiaryRFC)
                .MaximumLength(13).WithMessage($"{Resource.MaxStringLength} 13")
                .Matches(@"^$|^([A-Z&Ñ]{3,4}([0-9]{2})(0[1-9]|1[0-2])(0[1-9]|1[0-9]|2[0-9]|3[0-1])[A-Z\d]{3})$")
                .WithMessage(Resource.TheFieldFormatIsNotValid)
                .When(x => !string.IsNullOrWhiteSpace(x.beneficiaryRFC));

            RuleFor(x => x.email)
                .MaximumLength(50).WithMessage($"{Resource.MaxStringLength} 50")
                .Matches(@"^$|^[a-zA-Z0-9_-]+(?:\.[a-zA-Z0-9_-]+)*@(?:[a-zA-Z0-9]{1,20}(?:[a-zA-Z0-9-]*[a-zA-Z0-9])?\.)+[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?$")
                .WithMessage(Resource.TheFieldFormatIsNotValid)
                .When(x => !string.IsNullOrWhiteSpace(x.email));

        }

    }
}
