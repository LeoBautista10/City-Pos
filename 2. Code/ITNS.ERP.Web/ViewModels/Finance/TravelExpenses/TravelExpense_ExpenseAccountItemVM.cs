using ITNS.ERP.Model.System.enums.Finance.TravelExpenses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.TravelExpenses
{
    public class TravelExpense_ExpenseAccountItemVM
    {
        public int? Id { get; set; }
        public string FileName { get; set; }
        public TypeReservationFiles? TypeFile { get; set; }
        public string Comments { get; set; }
        public decimal? Amount { get; set; }
        public bool FileSaved { get; set; }
        public HttpPostedFileBase File { get; set; }

        public TravelExpense_ExpenseAccountItemVM(TypeReservationFiles type, decimal? Amount)
        {
        
            this.TypeFile = type;
            this.Amount = Amount;
        }
        public TravelExpense_ExpenseAccountItemVM(Model.TravelExpensesExpenseAccountItem i) {
            this.Id = i.Id;
            this.FileName = i.FileName;
            this.TypeFile = i.TypeFile;
            this.Comments = i.Comments;
            this.Amount = i.Amount;
            this.FileSaved = !string.IsNullOrEmpty(i.FileName);
           
        }
        public TravelExpense_ExpenseAccountItemVM() { }
    }
}