using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.Retail
{
    public class RetailReasonForCancellationVMValidator: AbstractValidator<RetailReasonForCancellationVM>
    {
        public RetailReasonForCancellationVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required)
                                .MaximumLength(10).WithMessage(Resource.MaxStringLength + "10");

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required)
                                .MaximumLength(120).WithMessage(Resource.MaxStringLength + "120");
            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");
            RuleFor(r => r.TypeOperation_CancelReason).NotNull().WithMessage(Resource.Required);

        }
    }
}