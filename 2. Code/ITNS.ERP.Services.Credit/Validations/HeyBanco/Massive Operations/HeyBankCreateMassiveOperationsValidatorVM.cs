using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.Massive_Operations.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Validations.HeyBanco.Massive_Operations
{
    class HeyBankCreateMassiveOperationsValidatorVM : AbstractValidator<HeyBankCreateMassiveOperationsVM>
    {
        public HeyBankCreateMassiveOperationsValidatorVM()
        {

            RuleFor(x => x.operationType)
                .NotEmpty().WithMessage(Resource.Required);

            RuleFor(x => x.file)
                .NotNull().WithMessage(Resource.File + Resource.Required);

            RuleFor(x => x.file.content)
                .Matches("^(?:[A-Za-z0-9+/]{4})*(?:[A-Za-z0-9+/]{2}==|[A-Za-z0-9+/]{3}=)?$")
                .WithMessage(Resource.TheFieldFormatIsNotValid)
                .When(x => x.file != null);

            RuleFor(x => x.file.name)
                .MaximumLength(50).WithMessage($"{Resource.MaxStringLength} 50")
                .Matches(@"^[A-Z0-9]+\.csv$|[A-Z0-9]+\.xml$")
                .WithMessage(Resource.TheFieldFormatIsNotValid)
                .When(x => x.file != null);

            RuleFor(x => x.file.format)
                .NotEmpty().WithMessage(Resource.Required)
                .When(x => x.file != null);

        }

    }
}
