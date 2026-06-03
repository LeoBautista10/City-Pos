using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Validations.Finance.TravelExpenses;
using ITNS.ERP.Web.ViewModels.Finance.TravelExpenses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations
{
    public class TravelExpensesVMValidator : AbstractValidator<TravelExpensesVM>
    {
        public TravelExpensesVMValidator()
        {
            RuleFor(r => r.CurrencyId).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.TypeDiem).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.OriginId).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.DestinationId).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.DateDeparture).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.DateReturn).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.TicketIds).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.ContractExcepcionServiceId).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.TravelDays).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.StateOriginId).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.StateDestinationId).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.StateOriginId).NotNull().WithMessage(Resource.Required);
            //RuleFor(r => r.ExtraAmount).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.TotalExpenditureProject).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.TotalDepositAmount).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Reason).NotNull().WithMessage(Resource.Required);


            When(r => r.Lodging == true, () =>
             {
                 RuleFor(r => r.PerDiemLodging).NotEmpty().WithMessage(Resource.Required);

                 RuleFor(r => r.AccommodaAtionmount).NotEmpty().WithMessage(Resource.Required)
                  .GreaterThan(0).When(r => r.Lodging).WithMessage(Resource.CustomerRequestAmountError);

             });


            When(r => r.Transport == true, () =>
            {
                RuleFor(r => r.TypeTransportId).NotEmpty().WithMessage(Resource.Required)
                .GreaterThan(0).When(r => r.Transport).WithMessage(Resource.CustomerRequestAmountError);
                RuleFor(r => r.TransportAmount)
                              .NotEmpty().WithMessage(Resource.Required)
                              .GreaterThan(0).When(r => r.Transport).WithMessage(Resource.CustomerRequestAmountError);
                //RuleFor(r => r.TollboothAmount).NotEmpty().WithMessage(Resource.Required)
                 //.GreaterThan(0).When(r => r.Transport).WithMessage(Resource.CustomerRequestAmountError);
            });
            When(r => r.Food == true, () =>
            {
                RuleFor(r => r.FoodAmount)
                .NotEmpty().WithMessage(Resource.Required)
                .GreaterThan(0).When(r => r.Food).WithMessage(Resource.CustomerRequestAmountError);

            });
            When(r => r.Taxis == true, () =>
            {
                RuleFor(r => r.TaxisAmount).NotEmpty()
                                           .WithMessage(Resource.Required)
                                           .GreaterThan(0)
                                           .When(r => r.Taxis)
                                           .WithMessage(Resource.CustomerRequestAmountError);
            });
            When(r => r.ExpensesPurchaseCash == true, () =>
            {
                RuleFor(r => r.ReasonExpensesPurchaseCash).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.CashAmount).NotEmpty()
                                          .WithMessage(Resource.Required)
                                          .GreaterThan(0)
                                          .When(r => r.ExpensesPurchaseCash)
                                          .WithMessage(Resource.CustomerRequestAmountError);
            });

            When(r => r.Action == "AddExpenseAccount" && r.IsRequest==true, () => {

                RuleFor(r => r.TravelExpense_ExpenseAccountVM).NotNull().WithMessage(Resource.Required);
                RuleFor(r => r.TravelExpense_ExpenseAccountVM.Lst_ExpenseAccountItemVM).NotNull()
                                                                                       .WithMessage(Resource.Required);
                
                //When(r => r.TravelExpense_ExpenseAccountVM != null, () => {
                    RuleFor(r => r.TravelExpense_ExpenseAccountVM.Comments).MaximumLength(300).WithMessage(Resource.MaxStringLength+" 300");
                    RuleFor(r => r.TravelExpense_ExpenseAccountVM.Lst_ExpenseAccountItemVM).NotNull().WithMessage(Resource.Required);


                    When(r => r.Lodging == true && r.PerDiemLodging !=true , () =>
                    {
                        RuleForEach(r => r.TravelExpense_ExpenseAccountVM.Lst_ExpenseAccountItemVM).SetValidator(new TravelExpense_ExpenseAccountItemVMValidator(true));
                    });

                When(r => r.PerDiemLodging !=false, () =>
                {
                    RuleForEach(r => r.TravelExpense_ExpenseAccountVM.Lst_ExpenseAccountItemVM).SetValidator(new TravelExpense_ExpenseAccountItemVMValidator(false));
                });

                // });


            });

            When(r => r.Action == "Reservations", () => {
                RuleForEach(r => r.Lst_TravelExpensesReservationFilesVM).SetValidator(new TravelExpensesReservationFilesVMValidator());
            });
        }
    }
}