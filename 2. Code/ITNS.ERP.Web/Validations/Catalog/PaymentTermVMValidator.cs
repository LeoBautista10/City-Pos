using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class PaymentTermVMValidator : AbstractValidator<PaymentTermsVM>
    {

        public PaymentTermVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty()
                  .WithMessage(Resource.Required);
            RuleFor(r => r.Code).Length(0, 10)
                .WithMessage(Resource.MaxStringLength + "10");

            RuleFor(r => r.Name).NotEmpty()
                .WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 250)
                .WithMessage(Resource.MaxStringLength + "250");

            RuleFor(r => r.Days).NotEmpty()
                .WithMessage(Resource.Required);

            RuleFor(r => r.Days).GreaterThanOrEqualTo(0)
                .WithMessage(Resource.GreaterThanOrEqualTo +" 0");

            RuleFor(m => m.Description).MaximumLength(300)
                .WithMessage(Resource.MaxStringLength + " 300");
        }
    }
}