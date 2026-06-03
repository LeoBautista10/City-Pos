using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit
{
    public class Cre_DinamicoPonderacionCliente : CommonTableTrackingWithId
    {
        public Cre_DinamicoPonderacionCliente()
        {
            this.CreDinamicoPuntosCliente = new HashSet<Cre_DinamicoPuntosCliente>();

        }

        public CriterioEvaluacionCliente Tipo { get; set; }
        public decimal Ponderacion { get; set; }
        public virtual ICollection<Cre_DinamicoPuntosCliente> CreDinamicoPuntosCliente { get; set; }

    }
}
