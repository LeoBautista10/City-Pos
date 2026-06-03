using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Model.System.enums.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.TravelExpenses
{
    public class TravelExpensesAuthorizations
    {
        public string Observation { get; set; }
        public TravelExpensesStatus? Authorize { get; set; }

        public TravelExpensesAuthorizations() { }
    }
}