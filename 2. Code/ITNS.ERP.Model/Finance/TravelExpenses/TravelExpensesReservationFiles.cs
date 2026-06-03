using ITNS.ERP.Model.System.enums.Finance.TravelExpenses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class TravelExpensesReservationFiles: CommonTableTrackingWithId
    {
        public int TravelExpensesId_FK { get; set; }
        public string FileName { get; set; }
        public string Comments { get; set; }
        public TypeReservationFiles TypeFile { get; set; }

        public TravelExpenses TravelExpenses { get; set; }
    }
}
