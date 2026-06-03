using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.STP
{
    public class Cre_STPHistoricoConsultaConciliacion : CommonTableTrackingWithId
    {
        public string Info { get; set; }
        public DateTime FechaConsulta { get; set; }
        public Cre_STPHistoricoConsultaConciliacion() { }
    }
}
