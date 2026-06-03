using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreAppLog : CommonTableTrackingWithId
    {
        public AppLogTipo Tipo { get; set; }
        public string Telefono { get; set; }
        public int? CreditoId_FK { get; set; }
        public DateTime Fecha { get; set; }
    }
}
