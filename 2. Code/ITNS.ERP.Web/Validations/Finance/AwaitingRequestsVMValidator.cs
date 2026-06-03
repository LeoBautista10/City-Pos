using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Finance
{
    public class AwaitingRequestsVMValidator: AbstractValidator<AwaitingRequestsVM>
    {
        public AwaitingRequestsVMValidator()
        {
            RuleFor(a => a.Lst_Items).NotNull().WithMessage(Resource.Required);
            RuleForEach(a => a.Lst_Items).SetValidator(new AwaitingRequestsItemVMValidator());
        }
    }
    public class AwaitingRequestsItemVMValidator: AbstractValidator<AwaitingRequestsItemsVM>
    {
        public AwaitingRequestsItemVMValidator()
        {
            RuleFor(r => r.Id).NotEmpty().WithMessage(Resource.AnUnexpectedError);
            RuleFor(r => r.Observations).MaximumLength(250).WithMessage(Resource.MaxStringLength + "250");
        }
    }
}