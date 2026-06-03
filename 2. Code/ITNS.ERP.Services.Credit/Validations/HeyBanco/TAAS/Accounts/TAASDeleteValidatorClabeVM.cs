using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.TAAS.Accounts.Delete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Validations.HeyBanco.TAAS.Accounts
{
    public class TAASDeleteValidatorClabeVM : AbstractValidator<TAASDeleteClabeVM>
    {
        public TAASDeleteValidatorClabeVM()
        {
            RuleFor(x => x.accountId)
                .NotEmpty().WithMessage(Resource.Required)
                .Matches("^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$")
                .WithMessage(Resource.TheFieldFormatIsNotValid);

        }
    }
}
