using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Recipient_Accounts.Update;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Validations.HeyBanco.DAAS.Recipient_Accounts
{
    public class DAASUpdateRecipientAccountsValidatorVM : AbstractValidator<DAASUpdateRecipientAccountsRecipientVM>
    {
        public DAASUpdateRecipientAccountsValidatorVM()
        {
            RuleFor(x => x.recipientAccountId)
                .NotEmpty().WithMessage(Resource.Required)
                .Matches(@"^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$")
                .WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.alias)
                .NotEmpty().WithMessage(Resource.Required)
                .MinimumLength(3).WithMessage($"{Resource.MinStringLength} 3")
                .MaximumLength(50).WithMessage($"{Resource.MaxStringLength} 50")
                .Matches("^[A-ZÑa-zñ0-9 .!#$%&'()*+\\-/:;?@_áéíóú¿¡]+$")
                .WithMessage(Resource.TheFieldFormatIsNotValid);


            RuleFor(x => x.email)
                .MaximumLength(50).WithMessage($"{Resource.MaxStringLength} 50")
                .Matches(@"^$|^[a-zA-Z0-9_-]+(?:\.[a-zA-Z0-9_-]+)*@(?:[a-zA-Z0-9]{1,20}(?:[a-zA-Z0-9-]*[a-zA-Z0-9])?\.)+[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?$")
                .WithMessage(Resource.TheFieldFormatIsNotValid)
                .When(x => !string.IsNullOrWhiteSpace(x.email));

        }

    }
}
