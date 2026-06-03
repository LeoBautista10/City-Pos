using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Finance.TravelExpenses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Finance.TravelExpenses
{
    public class TravelExpensesReservationFilesVMValidator: AbstractValidator<TravelExpensesReservationFilesVM>
    {
       public TravelExpensesReservationFilesVMValidator()
        {
            
                RuleFor(r => r.TypeFile).NotNull().WithMessage(Resource.Required);
                RuleFor(r => r.File).NotNull().WithMessage(Resource.Required);
                RuleFor(r => r.FileName).NotNull().WithMessage(Resource.Required);
                RuleFor(r => r.Comments).MaximumLength(250).WithMessage(string.Format("{0} 250", Resource.MaxStringLength));
            
        }
    }
}