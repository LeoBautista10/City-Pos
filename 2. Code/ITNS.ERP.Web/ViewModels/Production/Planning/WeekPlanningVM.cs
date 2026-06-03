using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Production.Planning
{
    public class WeekPlanningVM
    {
        public int year { get; set; }
        public int weeknumber { get; set; }
        public bool active { get; set; }

        public WeekPlanningVM(int WN, bool AC, int Year)
        {
            this.year = Year;
            this.weeknumber = WN;
            this.active = AC;
        }
    }
}