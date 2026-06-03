using ITNS.ERP.Model.System.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class TravelExpensesTickets
    {
        public int FolioId_FK { get; set; }
        public int TravelExpensesId_FK { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public virtual Folios Folios { get; set; }
        public virtual TravelExpenses TravelExpenses { get; set; }
        public virtual User User { get; set; }
    }
}
