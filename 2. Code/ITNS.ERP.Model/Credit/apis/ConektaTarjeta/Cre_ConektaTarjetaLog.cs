using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.ConektaTarjeta
{
    public class Cre_ConektaTarjetaLog : CommonTableTrackingWithId
    {
        public string Info { get; set; }
        public DateTime Fecha { get; set; }

        public Cre_ConektaTarjetaLog() { }
    }
}
