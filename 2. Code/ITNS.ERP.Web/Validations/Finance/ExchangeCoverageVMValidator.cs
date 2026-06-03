using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Finance.CreditNotes;
using ITNS.ERP.Web.ViewModels.Finance.ExchangeCoverage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Finance
{
    public class ExchangeCoverageVMValidator : AbstractValidator<ExchangeCoverageVM>
    {
        public ExchangeCoverageVMValidator() {

            RuleFor(r => r.Observation).Length(0, 250).WithMessage(Resource.MaxStringLength + "250");
            RuleFor(r => r.ExchangeRate).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ExchangeRate).GreaterThan(0).WithMessage(Resource.GreaterThan+" 0");
            RuleFor(r => r.CurrencyId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Contract).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Contract).MaximumLength(25).WithMessage(Resource.MaxStringLength + " 25");
            RuleFor(r => r.DateContract).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.DueDate).NotEmpty().WithMessage(Resource.Required);

           
        }

    }
}