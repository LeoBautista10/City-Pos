using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class CurrencyVMValidator:AbstractValidator<CurrencyVM>
    {
       public CurrencyVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty()
               .WithMessage(Resource.CodeRequired);
            RuleFor(r => r.Code).Length(0, 10)
                .WithMessage(Resource.MaxStringLength + "10");

            RuleFor(r => r.Name).NotEmpty()
                .WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120)
                .WithMessage(Resource.MaxStringLength + "120 ");

            RuleFor(r => r.ExchangeRate).NotEmpty()
                .WithMessage(Resource.Required);
            RuleFor(r => r.ExchangeRate).GreaterThan(0)
                .WithMessage(Resource.GreaterThan+"0");
        }
    }
}