using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.KPIS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.KPIS
{
    public class KPIS_ParametersItemsValidators : AbstractValidator<KPIS_ParametersItemsVM>
    {
        public KPIS_ParametersItemsValidators()
        {
            RuleFor(a => a.Value).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.Value).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
        }
    }
}