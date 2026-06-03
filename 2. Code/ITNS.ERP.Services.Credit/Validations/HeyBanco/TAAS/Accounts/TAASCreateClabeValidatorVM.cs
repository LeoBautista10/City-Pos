using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.TAAS.Accounts.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Validations.HeyBanco.TAAS.Accounts
{
    public class TAASCreateClabeValidatorVM : AbstractValidator<TAASCreateClabeVM>
    {
        public TAASCreateClabeValidatorVM()
        {
            RuleFor(x => x.clientUserId)
                .NotEmpty().WithMessage(Resource.Required)
                .MinimumLength(1).WithMessage($"{Resource.MinStringLength} 1")
                .MaximumLength(60).WithMessage($"{Resource.MaxStringLength} 60")
                .Matches("^[A-Za-z0-9/-]+$").WithMessage(Resource.TheFieldFormatIsNotValid);


            RuleFor(x => x.name)
                .MaximumLength(50).WithMessage($"{Resource.MaxStringLength} 50")
                .Matches("^[A-ZÑa-zñ\\s]*$").WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.lastName)
                .MaximumLength(50).WithMessage($"{Resource.MaxStringLength} 50")
                .Matches("^[A-ZÑa-zñ\\s]*$").WithMessage(Resource.TheFieldFormatIsNotValid);

            //RuleFor(x => x.rfc)
            //    .MinimumLength(12).WithMessage($"{Resource.MinStringLength} 12")
            //    .MaximumLength(13).WithMessage($"{Resource.MaxStringLength} 13")
            //    .Matches(@"^$|^([A-Z,ñ,&]{3,4}([0-9]{2})(0[1-9]|1[0-2])(0[1-9]|1[0-9]|2[0-9]|3[0-1])[A-Z|\d]{3})$")
            //    .WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.email)
                .MinimumLength(10).WithMessage($"{Resource.MinStringLength} 10")
                .MaximumLength(150).WithMessage($"{Resource.MaxStringLength} 150")
                .Matches(@"^[a-zA-Z0-9_-]+(?:\.[a-zA-Z0-9_-]+)*@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?\.)+[a-zA-Z0-9]{2,7}(?:[a-zA-Z0-9-]*[a-zA-Z0-9])?$")
                .WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.alias)
                .MinimumLength(3).WithMessage($"{Resource.MinStringLength} 3")
                .MaximumLength(50).WithMessage($"{Resource.MaxStringLength} 50")
                .WithMessage(Resource.TheFieldFormatIsNotValid);



        }

    }
}
