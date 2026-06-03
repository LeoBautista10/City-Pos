using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreEvaluacionHistoricoCelGarantia : CommonTableTrackingWithId
    {
        public string DescripcionParametro { get; set; }
        public decimal Reduccion{ get; set; }
        public bool Calificacion { get; set; }

        public int EvaluacionHistoricoId_FK { get; set; }
        public virtual CreEvaluacionHistorico EvaluacionHistorico { get; set; }


    }

}
