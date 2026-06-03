using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.Enums;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.CAAS.Collection_Links.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Validations.HeyBanco.CAAS.Collections_Links
{
    public class CAASCreateCollectionLinkValidatorVM : AbstractValidator<CAASCreateCollectionLinkVM>
    {
        public CAASCreateCollectionLinkValidatorVM()
        {
            RuleFor(x => x.concept)
                .NotEmpty().WithMessage(Resource.Required)
                .Matches("^([0-9a-zA-ZáéíóúüÁÉÍÓÚÜñÑ,.()\n ]{1,255})$").WithMessage(Resource.TheFieldFormatIsNotValid);


            RuleFor(x => x.amount)
                .NotEmpty().WithMessage(Resource.Required)
                .InclusiveBetween(0.01m, 99999999999999.98m)
                    .WithMessage($"{Resource.StringLength} 0.01 y 99999999999999.98")
                .Must(value => value % 0.01m == 0)
                    .WithMessage(Resource.TheAmountMustHaveAtMostTwoDecimalPlaces);

            RuleFor(x => x.notificationType)
                .NotEmpty().WithMessage(Resource.Required);

            RuleFor(x => x.email)
                 .NotEmpty().WithMessage(Resource.Required)
                 .MinimumLength(15).WithMessage($"{Resource.MinStringLength} 15")
                 .MaximumLength(50).WithMessage($"{Resource.MaxStringLength} 50")
                 .Matches(@"^[a-zA-Z0-9_-]+(?:\.[a-zA-Z0-9_-]+)*@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?\.)+[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?$").WithMessage(Resource.TheFieldFormatIsNotValid)
                 .When(x => x.notificationType != NotificationType.EMAIL);

            RuleFor(x => x.cellphone)
                .NotEmpty().WithMessage(Resource.Required)
                .Matches("^[0-9]{10}$").WithMessage(Resource.TheFieldFormatIsNotValid)
                .When(x => x.notificationType != NotificationType.EMAIL );


        }

    }
}
