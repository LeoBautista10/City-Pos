using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Sales;

namespace ITNS.ERP.Web.Validations.Sales
{
    public class InternalOrderItemVMValidator : AbstractValidator<InternalOrderItemVM>
    {
        public InternalOrderItemVMValidator()
        {
            RuleFor(r => r.Quantity).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.RequiredDate).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Comments).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");
        }
    }
}