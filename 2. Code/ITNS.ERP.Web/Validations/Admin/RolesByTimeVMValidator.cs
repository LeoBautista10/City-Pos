using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Admin
{
    public class RolesByTimeVMValidator : AbstractValidator<RolesByTimeVM>
    {
        public RolesByTimeVMValidator()
        {
            RuleFor(r => r.RolesId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.StartTime).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.EndTime).NotEmpty().WithMessage(Resource.Required);


        }
    }
}