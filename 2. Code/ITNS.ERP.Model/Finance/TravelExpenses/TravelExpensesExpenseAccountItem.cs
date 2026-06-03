using ITNS.ERP.Model.System.enums.Finance.TravelExpenses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class TravelExpensesExpenseAccountItem:CommonTableTrackingWithId
    {
        public int TravelExpensesExpenseAccountId_FK { get; set; }
        public string FileName { get; set; }
        public TypeReservationFiles? TypeFile { get; set; }
        public string Comments { get; set; }
        public decimal Amount { get; set; }

        public virtual TravelExpensesExpenseAccount TravelExpensesExpenseAccount { get; set; }
    }
}
