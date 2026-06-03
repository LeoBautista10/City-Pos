using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.HeyBank.TAAS
{
    public class HeyBankTAASLog : CommonTableTrackingWithId
    {
        public string Info { get; set; }
        public DateTime Fecha { get; set; }

        public HeyBankTAASLog() { }
    }
}
