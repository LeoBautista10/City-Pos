using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.ConektaEfectivo
{
    public class Cre_ConektaEfectivoConfig : CommonTableTrackingWithId
    {
        public string Nombre { get; set; }
        public string Valor { get; set; }

        public Cre_ConektaEfectivoConfig() { }
    }
}
