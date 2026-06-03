using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class CompanyAuthorizationRangeVMValidator : AbstractValidator<CompanyAuthorizationRangeVM>
    {
        public CompanyAuthorizationRangeVMValidator()
        {
            RuleFor(r => r.Start1).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.End1).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.End1).GreaterThan(m => m.Start1).WithMessage(Resource.GreaterThan + "{0}");
            RuleFor(r => r.UserId1).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Start2).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.End2).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.End2).GreaterThan(m => m.Start2).WithMessage(Resource.GreaterThan + "{0}");
            RuleFor(r => r.UserId2).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Start3).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.End3).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.End3).GreaterThan(m => m.Start3).WithMessage(Resource.GreaterThan + "{0}");
            RuleFor(r => r.UserId3).NotEmpty().WithMessage(Resource.Required);
        }
    }
}