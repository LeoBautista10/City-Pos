using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.MoonFlow
{
    public class Cre_MoonFlowTransacciones : CommonTableTrackingWithId
    {
        public Cre_MoonFlowEnums Tipo { get; set; }
        public DateTime Fecha { get; set; }
        public string Referencia1 { get; set; }
        public string Referencia2 { get; set; }
        public string Referencia3 { get; set; }
        public string Referencia4 { get; set; }
        public bool Exitoso { get; set; }

        public Cre_MoonFlowTransacciones() { }

    }
}
