using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Api.ViewModels.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Validations.Login
{
    public class ChangePasswordViewModelValidator : AbstractValidator<ChangePasswordViewModel>
    {
        public ChangePasswordViewModelValidator()
        {
            RuleFor(r => r.UserName).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.OldPassword).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.NewPassword).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.NewPassword).MinimumLength(6).WithMessage(Resource.MinStringLength + "6");

            RuleFor(r => r.ConfirmPassword).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ConfirmPassword).Equal(r => r.NewPassword).WithMessage(Resource.TheNewPasswordAndTheConfirmationDoNotMatch);

            RuleFor(r => r.NewPassword).NotEqual(r => r.OldPassword).WithMessage(Resource.NewPasswodNotEqualOldPassword);

        }
    }
}