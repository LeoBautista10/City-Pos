using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;


namespace ITNS.ERP.Web.Validations.Catalog
{
    public class AccountItemTypeVMValidator : AbstractValidator<AccountItemTypeVM>
    {
        public AccountItemTypeVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty()
                .WithMessage(Resource.CodeRequired);
            RuleFor(r => r.Code).Length(0, 10)
                .WithMessage(Resource.MaxStringLength + "10");


            RuleFor(r => r.Name).NotEmpty()
                .WithMessage(Resource.NameRequired);
            RuleFor(r => r.Name).Length(0, 120)
                .WithMessage(Resource.MaxStringLength + "120");


        }
    }
}