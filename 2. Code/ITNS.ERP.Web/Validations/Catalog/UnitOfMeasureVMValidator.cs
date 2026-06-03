using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;


namespace ITNS.ERP.Web.Validations.Catalog
{
    public class UnitOfMeasureVMValidator : AbstractValidator<UnitOfMeasureVM>
    {
        public UnitOfMeasureVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty()
                .WithMessage(Resource.CodeRequired);
            RuleFor(r => r.Code).Length(0, 10)
                .WithMessage(Resource.MaxStringLength + "10");


            RuleFor(r => r.Name).NotEmpty()
                .WithMessage(Resource.NameRequired);
            RuleFor(r => r.Name).Length(0, 120)
                .WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.CodeSAT).NotEmpty()
                .WithMessage(Resource.Required);
            RuleFor(r => r.CodeSAT).Length(0, 10)
                .WithMessage(Resource.MaxStringLength + "10");


            RuleFor(r => r.CodeDesacriptionSAT).NotEmpty()
                .WithMessage(Resource.Required);
            RuleFor(r => r.CodeDesacriptionSAT).Length(0, 120)
                .WithMessage(Resource.MaxStringLength + "120");



        }
    }
}