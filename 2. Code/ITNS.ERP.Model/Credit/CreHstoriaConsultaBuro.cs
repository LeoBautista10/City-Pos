using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreHstoriaConsultaBuro : CommonTableTrackingWithId
    {
        public decimal CalificacionBuro { get; set; }

        public int ClienteId_FK { get; set; }
        public virtual CreCliente Cliente { get; set; }


    }
}
