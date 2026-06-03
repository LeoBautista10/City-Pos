using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class TravelExpensesExpenseAccount:CommonTableTracking
    {
        public TravelExpensesExpenseAccount()
        {
            this.TravelExpensesExpenseAccountItem = new HashSet<TravelExpensesExpenseAccountItem>();
        }
        public int TravelExpensesId_FK { get; set; }
        public string Comments { get; set; }
        public decimal AmountToVerify { get; set; }//si es negativo, se le debe la persona que solicito el viatico
        public decimal PendingAmountAdministration { get; set; }
        /// <summary>
        /// Data adjusted
        /// </summary>
        public decimal? AdjustTotal { get; set; }
        public string FileNameVoucher { get; set; }
        public int? UserAdjustedId_FK { get; set; }
        public DateTime? DateAdjusted { get; set; }


        public User User { get; set; }

        public virtual ICollection<TravelExpensesExpenseAccountItem> TravelExpensesExpenseAccountItem { get; set; }
        public virtual TravelExpenses TravelExpenses { get; set; }
    }
}
