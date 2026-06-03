using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit
{
    public class CreAuditoriaResultados : CommonTableTrackingWithId
    {
        public DateTime FechaEjecucion { get; set; }
        public string NombreScript { get; set; }
        public string Resultado { get; set; }
        public string Descripcion { get; set; }
    }
}
