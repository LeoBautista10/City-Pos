using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.POS
{
    public class PreInventoryScheduleVMValidator : AbstractValidator<PreInventoryScheduleVM>
    {
        public PreInventoryScheduleVMValidator()
        {
            RuleFor(r => r.Day).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Cat_GroupId).NotEmpty().WithMessage(Resource.Required);
        }
    }
}