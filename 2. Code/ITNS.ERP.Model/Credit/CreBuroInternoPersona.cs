using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreBuroInternoPersona : CommonTableTrackingWithId
    {
        public DateTime Ingreso { get; set; }
        public DateTime? Liberacion { get; set; }
        public TipoBloqueoPersona TipoBloqueo { get; set; }
        public TipoEstatusBuroPersona EstatusBuro { get; set; }
        public int UserIngreso { get; set; }
        public string ComentarioIngreso { get; set; }
        public int? UserLiberacion { get; set; }
        public string ComentarioLiberacion { get; set; }

        public int ClienteId_FK { get; set; }
        public virtual CreCliente Cliente { get; set; }
    }

}
