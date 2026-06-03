using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreEvaluacion : CommonTableTrackingWithId
    {
        public string Pregunta { get; set; }
        public decimal Reduccion{ get; set; }
        public bool Evaluacion { get; set; }

        public int DispositivoId_FK { get; set; }
        public virtual CreDispositivo Dispositivo { get; set; }


    }

}
