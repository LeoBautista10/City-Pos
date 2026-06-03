using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;


namespace ITNS.ERP.Web.Validations.Catalog
{
    public class CustomerTagsVMValidator: AbstractValidator<CustomerTagsVM>
    {
        public CustomerTagsVMValidator()
        {
            RuleFor(r => r.CustomerId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Tag).NotEmpty().WithMessage(Resource.Required).MaximumLength(50).WithMessage(Resource.MaxStringLength + " 50");


            RuleFor(r => r.Tag)
            .Matches("^[a-zA-Z]+$")
            .When(r => !r.IsTelcel && !IsLessPagoContext()) // Solo aplica cuando IsTelcel es false
            .WithMessage("El TAG solo puede contener letras (A-Z, a-z) cuando ES PAYJPOY.");

            RuleFor(r => r.Tag)
           .Matches("^[0-9]+$")
           .When(r => r.IsTelcel)
           .WithMessage("El TAG solo puede contener números (0-9) cuando ES TELCEL.");

        }

        private bool IsLessPagoContext()
        {
            var httpContext = System.Web.HttpContext.Current;
            return httpContext?.Request?.Form["IsLessPagoContext"] == "true";
        }
    }
}