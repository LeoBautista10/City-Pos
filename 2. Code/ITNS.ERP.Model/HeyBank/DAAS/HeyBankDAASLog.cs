using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.HeyBank.DAAS
{
    public class HeyBankDAASLog : CommonTableTrackingWithId
    {
        public string Info { get; set; }
        public DateTime Fecha { get; set; }

        public HeyBankDAASLog() { }
    }
}
