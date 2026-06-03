using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CrePublicidad : CommonTableTrackingWithId
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public CanalPublicidad Canal { get; set; }
        public string FotoPath { get; set; }
        public bool Activo { get; set; }
    }

}
