using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreCelularEvaluacion : CommonTableTrackingWithId
    {
        public string Nombre { get; set; }
        public decimal Reduccion{ get; set; }
        public bool Activo { get; set; }
    }

}
