using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Admin;

namespace ITNS.ERP.Web.Validations.Admin
{
    public class RegisterViewModelValidator : AbstractValidator<RegisterViewModel>
    {
        public RegisterViewModelValidator()
        {
            RuleFor(r => r.UserName).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.UserName).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.LastName).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.LastName).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Email).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Email).EmailAddress().WithMessage(Resource.EmailInvalid);
            RuleFor(r => r.Email).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Phone).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.CellPhone).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.WarehouseId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.CompanyIds).Must(r => r != null).WithMessage(Resource.UserError1);
            //RuleFor(r => r.CompanyIds).Must(r => r != null).WithMessage(Resource.UserError1).OverridePropertyName("");

            RuleFor(r => r.RoleIds).Must(r => r != null).WithMessage(Resource.UserError2);
            RuleFor(r => r.UserTypeId).NotNull().WithMessage(Resource.Required);
        }
    }

    public class LoginViewModelValidator : AbstractValidator<LoginViewModel>
    {
        public LoginViewModelValidator()
        {
            RuleFor(r => r.UserName).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Password).NotEmpty().WithMessage(Resource.Required);
        }
    }

    public class TwoFactorValidator : AbstractValidator<TwoFactor>
    {
        public TwoFactorValidator()
        {
            RuleFor(r => r.TwoFactorCode).NotEmpty().WithMessage(Resource.Required);
        }
    }
    public class ChangePasswordViewModelValidator : AbstractValidator<ChangePasswordViewModel>
    {
        public ChangePasswordViewModelValidator()
        {
            RuleFor(r => r.OldPassword).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.NewPassword).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.NewPassword).MinimumLength(6).WithMessage(Resource.MinStringLength + "6");

            RuleFor(r => r.ConfirmPassword).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ConfirmPassword).Equal(r => r.NewPassword).WithMessage(Resource.TheNewPasswordAndTheConfirmationDoNotMatch);

            RuleFor(r => r.NewPassword).NotEqual(r => r.OldPassword).WithMessage(Resource.NewPasswodNotEqualOldPassword);
            
        }
    }
}