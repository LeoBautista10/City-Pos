using FluentValidation;
using ITNS.ERP.Web.ViewModels.KPIS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Localization;

namespace ITNS.ERP.Web.Validations.KPIS
{
    public class KPIS_ParametersVMValidator: AbstractValidator<KPIS_ParametersVM>
    {
        public KPIS_ParametersVMValidator()
        {
            RuleFor(a => a.AreaId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.Cat_IndicatorId).NotEmpty().WithMessage(Resource.Required);
        

            When(a => a.KPIS_ParametersItems != null, () => {
                RuleForEach(a => a.KPIS_ParametersItems).SetValidator(new KPIS_ParametersItemsValidators());
            });

            
                
            

        }

    }
}