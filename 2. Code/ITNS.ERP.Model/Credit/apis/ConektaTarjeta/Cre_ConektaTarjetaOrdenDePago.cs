using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.ConektaTarjeta
{
    public class Cre_ConektaTarjetaOrdenDePago : CommonTableTrackingWithId
    {
        public string NumeroOrden { get; set; }
        public string CheckoutId { get; set; }
        public decimal Monto { get; set; }
        public string NombreTarjeta { get; set; }
        public ConektaEstatusOrdenPagoTarjeta Estatus { get; set; }
        public DateTime? FechaVencim { get; set; }
        public DateTime? FechaAplicacion { get; set; }

        public int? MesExpiracionTarjeta { get; set; }
        public int? AnioExpiracionTarjeta { get; set; }
        public int? UltimosDigitosTarjeta  { get; set; }
        public string TokenId { get; set; }

        public int CreditoId_FK { get; set; }
        public virtual CreCredito Credito { get; set; }

    }
}
