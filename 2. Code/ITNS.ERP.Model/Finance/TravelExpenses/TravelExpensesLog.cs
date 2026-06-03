using ITNS.ERP.Model.System.enums.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model 
{ 

   public class TravelExpensesLog:CommonTableTrackingWithId
    {
        public int TravelExpensesId_FK { get; set; }
        public TravelExpensesStatus? EntryStatus { get; set; }
        public TravelExpensesStatus? ExitStatus { get; set; }
        public string Comments { get; set; }
        public decimal AverageTime { get; set; }
        public virtual TravelExpenses TravelExpenses { get; set; }
        public virtual User User { get; set; }
    }
}
