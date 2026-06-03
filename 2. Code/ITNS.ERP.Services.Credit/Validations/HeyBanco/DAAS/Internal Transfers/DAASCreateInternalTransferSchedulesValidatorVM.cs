using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Internal_Transfers.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Validations.HeyBanco.DAAS.Internal_Transfers
{
    public class DAASCreateInternalTransferSchedulesValidatorVM : AbstractValidator<DAASCreateInternalTransferSchedulesVM>
    {
        public DAASCreateInternalTransferSchedulesValidatorVM()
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

            RuleFor(x => x.transferDescription)
                .NotEmpty().WithMessage(Resource.Required)
                .MaximumLength(1).WithMessage($"{Resource.MaxStringLength} 1")
                .MaximumLength(40).WithMessage($"{Resource.MaxStringLength} 40")
                .Matches("^[A-ZÑa-zñ0-9 .!#$%&'()*+-/:;?@_áéíóú¿¡]+$").WithMessage(Resource.TheFieldFormatIsNotValid);

            RuleFor(x => x.sendReminder)
                .NotEmpty().WithMessage(Resource.Required);

            RuleFor(x => x.schedule)
                .NotNull().WithMessage(Resource.Required)
                .SetValidator(new DAASCreateInternalTransferScheduleValidatorVM());

        }
        public class DAASCreateInternalTransferScheduleValidatorVM : AbstractValidator<DAASCreateInternalTransferScheduleVM>
        {
            public DAASCreateInternalTransferScheduleValidatorVM()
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
