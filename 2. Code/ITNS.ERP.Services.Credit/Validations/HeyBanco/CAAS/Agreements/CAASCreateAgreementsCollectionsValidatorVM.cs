using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.Enums;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.CAAS.Agreements.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Validations.HeyBanco.CAAS.Agreements
{
    public class CAASCreateAgreementsCollectionsValidatorVM : AbstractValidator<CAASCreateAgreementsCollectionsVM>
    {
        public CAASCreateAgreementsCollectionsValidatorVM()
        {

            RuleFor(x => x.reference)
                 .NotEmpty().WithMessage(Resource.Required)
                 .MinimumLength(3).WithMessage($"{Resource.MinStringLength} 3")
                 .MaximumLength(30).WithMessage($"{Resource.MaxStringLength} 30")
                 .Matches("^[A-ZÑa-zñ0-9 .!#$%&'()*-/:;?@_áéíóú¿¡]+$").WithMessage(Resource.TheFieldFormatIsNotValid);


            RuleFor(x => x.amount)
                .NotEmpty().WithMessage(Resource.Required)
                .InclusiveBetween(0.01m, 99999999999999.98m)
                    .WithMessage($"{Resource.StringLength} 0.01 y 99999999999999.98")
                .Must(value => value % 0.01m == 0)
                    .WithMessage(Resource.TheAmountMustHaveAtMostTwoDecimalPlaces);

            RuleFor(x => x.periodicityId)
                .NotEmpty().WithMessage(Resource.Required);

            RuleFor(x => x.firstCollectionDate)
                .NotEmpty().WithMessage(Resource.Required);

            RuleFor(x => x.collectionValidity)
                .NotNull().WithMessage(Resource.Required)
                .SetValidator(new CAASCreateAgreementsCollectionValidatorVM());

        }
        public class CAASCreateAgreementsCollectionValidatorVM : AbstractValidator<CAASCreateAgreementsCollectionValidityVM>
        {
            public CAASCreateAgreementsCollectionValidatorVM()
            {
                RuleFor(x => x.type)
                     .NotEmpty().WithMessage(Resource.Required);

                RuleFor(x => x.validUntil)
                     .NotEmpty().WithMessage(Resource.Required)
                     .When(x => x.type == CAASTypeAgreementsCollections.CHARGES);

            }
        }
    }
}
