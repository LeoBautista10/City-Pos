using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;


namespace ITNS.ERP.Web.Validations.Catalog
{
    public class AccountVMValidator : AbstractValidator<AccountVM>
    {
        public AccountVMValidator()
        {


            //RuleFor(r => r.Cat_AccountType_ParentId_FK).NotEmpty()
            //    .WithMessage(Resource.Required);

            RuleFor(r => r.Position1).NotEmpty()
                .WithMessage(Resource.Required);

            RuleFor(r => r.Position2).NotEmpty()
                .WithMessage(Resource.Required);

            RuleFor(r => r.Position3).NotEmpty()
                .WithMessage(Resource.Required);

            RuleFor(r => r.Description).NotEmpty()
                .WithMessage(Resource.Required);


        }
    }
}