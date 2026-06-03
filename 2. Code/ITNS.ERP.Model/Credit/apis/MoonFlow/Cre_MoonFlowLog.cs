using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.MoonFlow
{
    public class Cre_MoonFlowLog : CommonTableTrackingWithId
    {
        public string Info { get; set; }
        public DateTime Fecha { get; set; }

        public Cre_MoonFlowLog() { }
    }
}
