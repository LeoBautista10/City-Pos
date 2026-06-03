using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Recipient_Accounts.Delete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Validations.HeyBanco.DAAS.Recipient_Accounts
{
    public class DAASDeleteRecipientAccountsValidatorVM : AbstractValidator<DAASDeleteRecipientAccountsRecipientVM>
    {
        public DAASDeleteRecipientAccountsValidatorVM()
        {
            RuleFor(x => x.recipientAccountId)
                .NotEmpty().WithMessage(Resource.Required)
                .Matches(@"^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$")
                .WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.accountNumber)
                .NotEmpty().WithMessage(Resource.Required)
                .MinimumLength(10).WithMessage($"{Resource.MinStringLength} 10")
                .MaximumLength(18).WithMessage($"{Resource.MaxStringLength} 18")
                .Matches("^[0-9]+$").WithMessage(Resource.TheFieldFormatIsNotValid);
        }

    }
}
