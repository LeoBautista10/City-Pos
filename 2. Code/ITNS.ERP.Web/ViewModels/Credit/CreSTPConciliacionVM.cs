using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Localization;
using ITNS.ERP.Model.Credit.apis.STP;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreSTPConciliacionVM
    {
        public string FechaTransaccion { get; set; }
        public string ClaveRastreo { get; set; }
        public string MontoRecibidoTransaccion { get; set; }
        public string MontoRecibidoConciliacionSTP { get; set; }
        public string TipoConciliacion { get; set; }
        public string Diferencia { get; set; }
        public string CreditoId { get; set; }
        public CreSTPConciliacionVM(Cre_STPConciliacion CreSTPConciliacion)
        {
            this.FechaTransaccion = CreSTPConciliacion.FechaOperacion.ToString("dd-MM/yyyy");
            this.ClaveRastreo = CreSTPConciliacion.ClaveRastreo;

            this.MontoRecibidoTransaccion = CreSTPConciliacion.MontoRecibidoTransaccion.HasValue?
                CreSTPConciliacion.MontoRecibidoTransaccion.Value.ToString("C"): Resource.NA;

            this.MontoRecibidoConciliacionSTP = CreSTPConciliacion.MontoRecibidoConciliacionSTP.HasValue ?
                CreSTPConciliacion.MontoRecibidoConciliacionSTP.Value.ToString("C") : Resource.NA;

            this.TipoConciliacion = CreSTPConciliacion.EstatusConciliacion.ToString();
            this.Diferencia =
                Math.Abs(
                    (CreSTPConciliacion.MontoRecibidoConciliacionSTP ?? 0) -
                    (CreSTPConciliacion.MontoRecibidoTransaccion ?? 0)
                ).ToString("C");

            this.CreditoId = CreSTPConciliacion.CreditoId_FK.HasValue ?
                CreSTPConciliacion.CreditoId_FK.Value.ToString() : Resource.NA;


        }
    }
}