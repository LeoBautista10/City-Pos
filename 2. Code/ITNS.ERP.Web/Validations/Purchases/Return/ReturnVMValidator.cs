using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Purchases.Return;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.Validations.Purchases.Return
{
    public class ReturnVMValidator : AbstractValidator<ReturnVM>
    {
        public ReturnVMValidator()
        {
            RuleFor(r => r.ProviderId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.InvoiceFolio).NotEmpty().WithMessage(Resource.Required);

            RuleFor(m => m.Item).Must(ReturnOne).WithMessage(Resource.ReturnError);

            RuleForEach(c => c.Item).SetValidator(new ReturnItemVMValidator());
        }

        private bool ReturnOne(IEnumerable<ReturnItemVM> Items)
        {
            if (Items.Any(a => a.ToReturn > 0))
                return true;
            else
                return false;
        }
    }
}