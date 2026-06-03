using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.ConektaEfectivo
{
    public class Cre_ConektaEfectivoOrdenDePago : CommonTableTrackingWithId
    {
        public string NumeroOrden { get; set; }
        public string Referencia { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaVencim { get; set; }
        public ConektaEstatusOrdenPagoEfectivo Estatus { get; set; }

        public int CreditoId_FK { get; set; }
        public virtual CreCredito Credito { get; set; }

        public Cre_ConektaEfectivoOrdenDePago() { }
    }
}
