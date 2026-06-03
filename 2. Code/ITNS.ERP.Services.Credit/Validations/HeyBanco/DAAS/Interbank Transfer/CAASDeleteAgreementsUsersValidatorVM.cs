using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.CAAS.Agreements.Delete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Validations.HeyBanco.DAAS.Interbank_Transfer
{
    public class CAASDeleteAgreementsUsersValidatorVM : AbstractValidator<CAASDeleteAgreementsUsersVM>
    {
        public CAASDeleteAgreementsUsersValidatorVM()
        {
            RuleFor(x => x.userId)
                .NotEmpty().WithMessage(Resource.Required);
        }

    }
}
