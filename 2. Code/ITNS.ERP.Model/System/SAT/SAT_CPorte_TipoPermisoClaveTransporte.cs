using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SAT_CPorte_TipoPermisoClaveTransporte:CommonTableTrackingWithId
    {
        public SAT_CPorte_TipoPermisoClaveTransporte() { }

        public int Sys_SAT_CPorte_TipoPermisoId_FK { get; set; }
        public int Sys_SAT_CPorte_CveTransporte_Id_FK { get; set; }
        public virtual   SAT_CPorte_TipoPermiso SAT_CPorte_TipoPermiso { get; set; }
        public virtual SAT_CPorte_CveTransporte SAT_CPorte_CveTransporte { get; set; }
    }
}
