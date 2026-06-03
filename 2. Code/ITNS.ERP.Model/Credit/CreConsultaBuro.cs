using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreConsultaBuro : CommonTableTrackingWithId
    {
        public DateTime FechaConsulta { get; set; }
        public DateTime FechaFinVigencia { get; set; }
        public double Calificacion { get; set; }
        public bool Activo { get; set; }

        public int ClienteId_FK { get; set; }
        public virtual CreCliente Cliente { get; set; }

    }

}
