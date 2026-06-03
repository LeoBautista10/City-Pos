using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.Retail;

namespace ITNS.ERP.Web.Validations.Catalog.Retail
{
    public class RetailPaymentMethodVMValidator: AbstractValidator<RetailPaymentMethodVM>
    {
        public RetailPaymentMethodVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).Length(0, 10).WithMessage(Resource.MaxStringLength + "10");

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");
            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.Cat_CurrencyId).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.RequireReference).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.RequireVoucher).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.TpbRequired).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.FolioIneRequired).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Active).NotNull().WithMessage(Resource.Required);

            When(r => r.LimitPerPayment != null, () => {
                RuleFor(r => r.LimitPerPayment).GreaterThan(0).WithMessage(Resource.GreaterThan +" 0");
            });

            RuleFor(r => r.ReturnFolioRequired).NotNull().WithMessage(Resource.Required);
        }
    }
}