using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.ConektaEfectivo
{
    public class Cre_ConektaEfectivoTransacciones :  CommonTableTrackingWithId
    {
        public Cre_TransaccionesConektaEfectivo Tipo { get; set; }
        public DateTime Fecha { get; set; }
        public string Referencia1 { get; set; }
        public string Referencia2 { get; set; }
        public string Referencia3 { get; set; }
        public string Referencia4 { get; set; }
        public bool Exitoso { get; set; }
        public int? CreditoId_FK { get; set; }

        public virtual CreCredito Credito { get; set; }
        public decimal? Monto { get; set; }

        public Cre_ConektaEfectivoTransacciones() { }
    }
}
