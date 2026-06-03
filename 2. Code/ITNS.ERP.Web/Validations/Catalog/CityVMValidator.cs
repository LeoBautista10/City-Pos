using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class CityVMValidator : AbstractValidator<CityVM>
    {
        public CityVMValidator()
        {
            RuleFor(r => r.CountryId).NotEmpty()
           .WithMessage(Resource.Required);

            RuleFor(r => r.StateId).NotEmpty()
              .WithMessage(Resource.Required);

            RuleFor(r => r.Code).NotEmpty()
                .WithMessage(Resource.Required);
            RuleFor(r => r.Code).Length(0, 10)
                .WithMessage(Resource.MaxStringLength + "10");

          //  RuleFor(r => r.SAT_Code).NotEmpty()
          //.WithMessage(Resource.Required);
            RuleFor(r => r.SAT_Code).MaximumLength(10)
                .WithMessage(Resource.MaxStringLength + "10");


            RuleFor(r => r.Name).NotEmpty()
                .WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120)
                .WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Head).NotEmpty()
                .WithMessage(Resource.Required);
            RuleFor(r => r.Head).Length(0, 120)
                .WithMessage(Resource.MaxStringLength + "120");
        }
    }
}