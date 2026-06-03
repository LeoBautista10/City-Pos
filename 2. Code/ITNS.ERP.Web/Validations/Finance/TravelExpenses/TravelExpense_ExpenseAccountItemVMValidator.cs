using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums.Finance.TravelExpenses;
using ITNS.ERP.Web.ViewModels.Finance.TravelExpenses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Finance.TravelExpenses
{
    public class TravelExpense_ExpenseAccountItemVMValidator : AbstractValidator<TravelExpense_ExpenseAccountItemVM>
    {
        public TravelExpense_ExpenseAccountItemVMValidator(bool ValidateHotel)
        {
            RuleFor(r => r.TypeFile).NotNull().WithMessage(Resource.Required);

            When(r => r.TypeFile != TypeReservationFiles.AirplaneFlight && r.TypeFile != TypeReservationFiles.Hotel, () =>
            {
                RuleFor(r => r.Amount).NotNull().WithMessage(Resource.Required);
                RuleFor(r => r.Amount).GreaterThan(0).WithMessage(string.Format("{0} 0", Resource.GreaterThan));
                //RuleFor(r => r.File).NotNull().WithMessage(Resource.Required);
                RuleFor(r => r.FileName).NotNull().WithMessage(Resource.Required);
                When(a => a.FileSaved == false, () => {
                    RuleFor(r => r.File).NotNull().WithMessage(Resource.Required);
                });
            });

            When(r =>  r.TypeFile == TypeReservationFiles.Hotel && ValidateHotel==true, () => {
              
                    RuleFor(r => r.Amount).NotNull().WithMessage(Resource.Required);
                    RuleFor(r => r.Amount).GreaterThan(0).WithMessage(string.Format("{0} 0", Resource.GreaterThan));

                When(a =>a.FileSaved==false, () => {
                    RuleFor(r => r.File).NotNull().WithMessage(Resource.Required);
                });
                RuleFor(r => r.FileName).NotNull().WithMessage(Resource.Required);
            });

        }
    }
}