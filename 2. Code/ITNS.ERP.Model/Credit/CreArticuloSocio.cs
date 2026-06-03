using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreArticuloSocio : CommonTableTrackingWithId
    {
        public int ArticuloId_FK { get; set; }
        public int SocioId_FK { get; set; }
    }

}
