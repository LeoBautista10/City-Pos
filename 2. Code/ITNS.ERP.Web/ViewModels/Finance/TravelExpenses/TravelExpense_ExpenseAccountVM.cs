using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Finance.TravelExpenses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.TravelExpenses
{
    public class TravelExpense_ExpenseAccountVM
    {
        public int? TravelExpensesId_FK { get; set; }
        public string Comments { get; set; }
        public decimal? VerifiedAmount { get; set; }
        public decimal? AmountToVerify { get; set; }//si es negativo, se le debe la persona que solicito el viatico
        public decimal? PendingAmountAdministration { get; set; }
        public decimal? AdjustTotal { get; set; } 
        public string FileNameTrasacction { get; set; }
        public HttpPostedFileBase FileVoucher { get; set; }

        public List<TravelExpense_ExpenseAccountItemVM> Lst_ExpenseAccountItemVM { get; set; }
        public TravelExpense_ExpenseAccountVM(TravelExpensesExpenseAccount a) {
            this.TravelExpensesId_FK = a.TravelExpensesId_FK;
            this.Comments = a.Comments;
            this.AmountToVerify =a.TravelExpenses.TotalExpenditureProject- a.AmountToVerify;
            this.VerifiedAmount = a.AmountToVerify;
            this.PendingAmountAdministration = a.PendingAmountAdministration;
            this.AdjustTotal = a.AdjustTotal;
            this.FileNameTrasacction = a.FileNameVoucher;
            

            this.Lst_ExpenseAccountItemVM = new List<TravelExpense_ExpenseAccountItemVM>();
            a.TravelExpensesExpenseAccountItem.ToList()
                                               .ForEach(expense => Lst_ExpenseAccountItemVM
                                               .Add(new TravelExpense_ExpenseAccountItemVM(expense)));

        }

        public TravelExpense_ExpenseAccountVM(Model.TravelExpenses t)
        {
            this.Lst_ExpenseAccountItemVM = new List<TravelExpense_ExpenseAccountItemVM>();

            if (t.Flights)
                this.Lst_ExpenseAccountItemVM.Add(new TravelExpense_ExpenseAccountItemVM(TypeReservationFiles.AirplaneFlight, 0));

            if (t.Lodging)
               this.Lst_ExpenseAccountItemVM.Add(new TravelExpense_ExpenseAccountItemVM(TypeReservationFiles.Hotel, t.AccommodaAtionmount));

            if (t.Transport)
            {
                this.Lst_ExpenseAccountItemVM.Add(new TravelExpense_ExpenseAccountItemVM(TypeReservationFiles.Transport, t.TransportAmount));
                this.Lst_ExpenseAccountItemVM.Add(new TravelExpense_ExpenseAccountItemVM(TypeReservationFiles.Toll, t.TollboothAmount));
            }

            if (t.Food)
               this.Lst_ExpenseAccountItemVM.Add(new TravelExpense_ExpenseAccountItemVM(TypeReservationFiles.Food, t.FoodAmount));

            if (t.Taxis)
               this.Lst_ExpenseAccountItemVM.Add(new TravelExpense_ExpenseAccountItemVM(TypeReservationFiles.Taxi, t.TaxisAmount));

            if (t.ExpensesPurchaseCash)
               this.Lst_ExpenseAccountItemVM.Add(new TravelExpense_ExpenseAccountItemVM(TypeReservationFiles.CashExpenses, t.CashAmount));

            if (t.ExtraAmount > 0)
               this.Lst_ExpenseAccountItemVM.Add(new TravelExpense_ExpenseAccountItemVM(TypeReservationFiles.Extra, t.ExtraAmount));

           this.VerifiedAmount = 0;
           this.AmountToVerify = t.TotalExpenditureProject;
        }

        public TravelExpense_ExpenseAccountVM() {
            this.Lst_ExpenseAccountItemVM = new List<TravelExpense_ExpenseAccountItemVM>();
        }

    }
}