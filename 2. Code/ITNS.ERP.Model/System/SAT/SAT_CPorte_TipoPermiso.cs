using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SAT_CPorte_TipoPermiso:CommonTableTrackingWithId
    {
        public SAT_CPorte_TipoPermiso() {
            this.SAT_CPorte_TipoPermisoClaveTransporte = new HashSet<SAT_CPorte_TipoPermisoClaveTransporte>();
            this.AutoTransporte = new HashSet<AutoTransporte>();
        }

        public string Code { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        public virtual ICollection<SAT_CPorte_TipoPermisoClaveTransporte> SAT_CPorte_TipoPermisoClaveTransporte { get; set; }
        public virtual ICollection<AutoTransporte> AutoTransporte { get; set; }
    }

    
}
