using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreCelFotos : CommonTableTrackingWithId
    {
        public string Nombre { get; set; }
        public string FotoPath { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaAlta { get; set; }
        public DateTime FechaUltimaModificacion { get; set; }

        public int DispositivoId_FK { get; set; }
        public virtual CreDispositivo Dispositivo { get; set; }


    }

}
