using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.Report
{
    public class PeriodVM
    {
        public PeriodVM() { }

        public string PeriodActual { get; set; }
        public int PeriodClosed { get; set; }
    }
}