using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit
{
    public class Cre_DinamicoPuntosCliente : CommonTableTrackingWithId
    {
        public int Cre_PonderacionCliente_FK { get; set; }
        public virtual Cre_DinamicoPonderacionCliente Cre_PonderacionCliente { get; set; }

        public TipoValor TipoValor { get; set; }

        public string Valor { get; set; }
        public int Puntos { get; set; }
    }
}
