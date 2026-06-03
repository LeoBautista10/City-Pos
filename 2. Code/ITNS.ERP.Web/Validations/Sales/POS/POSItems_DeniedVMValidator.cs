using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Web.Validations.Service;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Finance.CancellationInvoice;

namespace ITNS.ERP.Web.Validations
{
    public class POSItems_DeniedVMValidator : AbstractValidator<POSItems_DeniedVM>
    {
        public POSItems_DeniedVMValidator()
        {
            When(r => r.Cat_ItemId == null, () =>
            {
                RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);



            });
        }
    }
}