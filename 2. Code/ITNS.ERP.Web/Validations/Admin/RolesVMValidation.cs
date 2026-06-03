using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Admin;

namespace ITNS.ERP.Web.Validations.Admin
{
    public class RolesVMValidation : AbstractValidator<RolesVM>
    {
        public RolesVMValidation()
        {
            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            When(r=>r.System==false,()=>{
                RuleFor(r => r.CompanyId).NotEmpty().WithMessage(Resource.Required);
            });
        }
    }
}