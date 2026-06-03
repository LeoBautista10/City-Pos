using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.Enums;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Interbank_Transfer.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Validations.HeyBanco.DAAS.Interbank_Transfer
{
    public class DAASCreateInterbankTransferSchedulesValidatorVM : AbstractValidator<DAASCreateInterbankTransferSchedulesVM>
    {
        public DAASCreateInterbankTransferSchedulesValidatorVM()
        {

            RuleFor(x => x.issuerAccountNumber)
                .NotEmpty().WithMessage(Resource.Required)
                .Length(12).WithMessage($"{Resource.StringLength} 12")
                .Matches("^[0-9]{12}$").WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.recipientAccountId)
                .NotEmpty().WithMessage(Resource.Required)
                .Matches("^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$")
                .WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.amount)
                .NotEmpty().WithMessage(Resource.Required)
                .InclusiveBetween(0.01m, 99999999999999.98m)
                    .WithMessage($"{Resource.StringLength} 0.01 y 99999999999999.98")
                .Must(value => value % 0.01m == 0)
                    .WithMessage(Resource.TheAmountMustHaveAtMostTwoDecimalPlaces);

            RuleFor(x => x.concept)
                 .NotEmpty().WithMessage(Resource.Required)
                 .MinimumLength(1).WithMessage($"{Resource.MinStringLength} 1")
                 .MaximumLength(40).WithMessage($"{Resource.MaxStringLength} 40")
                 .Matches("^[A-ZÑa-zñ0-9 .!#$%&'()*+-/:;?@_áéíóú¿¡]+$").WithMessage(Resource.TheFieldFormatIsNotValid);


            RuleFor(x => x.numericalReference)
                .NotEmpty().WithMessage(Resource.Required)
                .Matches("^[0-9]+$").WithMessage(Resource.TheFieldFormatIsNotValid)
                .DependentRules(() =>
                {
                    RuleFor(x => x)
                        .Must(x => x.type != DAASTypeTransfer.TEF || x.numericalReference.Length == 8)
                        .WithMessage($"{Resource.StringLength} 8")
                        .Must(x => x.type != DAASTypeTransfer.SPEI || (x.numericalReference.Length >= 1 && x.numericalReference.Length <= 7))
                        .WithMessage($"{Resource.MinStringLength} 1 {Resource.MaxStringLength} 7");
                });


            RuleFor(x => x.type)
                 .NotEmpty().WithMessage(Resource.Required);

            RuleFor(x => x.sendReminder)
                 .NotEmpty().WithMessage(Resource.Required);


            RuleFor(x => x.schedule)
                .NotNull().WithMessage(Resource.Required)
                .SetValidator(new DAASCreateInterbankTransferScheduleValidatorVM());

        }
        public class DAASCreateInterbankTransferScheduleValidatorVM : AbstractValidator<DAASCreateInterbankTransferScheduleVM>
        {
            public DAASCreateInterbankTransferScheduleValidatorVM()
            {
                RuleFor(x => x.frequency)
                     .NotEmpty().WithMessage(Resource.Required);

                RuleFor(x => x.period)
                     .NotEmpty().WithMessage(Resource.Required);

                RuleFor(x => x.initialDate)
                     .NotEmpty().WithMessage(Resource.Required);

                RuleFor(x => x.numberOfExecutions)
                    .InclusiveBetween(1, 10)
                    .When(x => x.numberOfExecutions.HasValue)
                    .WithMessage($"{Resource.MinimumRange}1 {Resource.MaximumRange}10");

            }
        }

    }
}
