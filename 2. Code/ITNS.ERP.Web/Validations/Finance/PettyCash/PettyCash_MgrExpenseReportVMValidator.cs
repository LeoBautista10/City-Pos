using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Finance.PettyCashRequests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Finance.PettyCash
{
    public class PettyCash_MgrExpenseReportVMValidator: AbstractValidator<PettyCash_MgrExpenseReportVM>
    {
        public PettyCash_MgrExpenseReportVMValidator()
        {
            RuleFor(r => r.PettyCashId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ReplenishmentMoney).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Comments).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");
            RuleFor(r => r.Items).NotNull().WithMessage(Resource.Required2);

            When(r => r.Authorize ==Model.System.enums.Finance.PettyCashRequestExpense_Status.Rejected, () => {
                RuleFor(r => r.CommentsAuthorization).NotEmpty().WithMessage(Resource.Required);
            });
            RuleFor(r => r.CommentsAuthorization).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");
        }
    }
}