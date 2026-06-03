using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ITNS.ERP.Services.Credit.STP.STPService;

namespace ITNS.ERP.Services.Credit.ViewModels.STP
{
    public class STPConciliacionVM
    {
        public DateTime FechaTransaccion { get; set; }
        public string ClaveRastreo { get; set;}
        public decimal Monto { get; set; }
        public bool? Aplicado { get; set; }
        public decimal? MontoReportadoSTP { get; set; }
        public TipoConciliacion Conciliacion { get; set; }
        public string Estado { get; set; }
        public decimal? Diferencia { get; set; }
        public STPConciliacionVM() { }
        public STPConciliacionVM(STPConciliacionVM ConciliacionSTP)
        {
            this.FechaTransaccion = ConciliacionSTP.FechaTransaccion;
            this.ClaveRastreo = ConciliacionSTP.ClaveRastreo;
            this.Monto = ConciliacionSTP.Monto;
            this.Aplicado = ConciliacionSTP.Aplicado;
            this.MontoReportadoSTP = ConciliacionSTP.MontoReportadoSTP;
            this.Conciliacion = ConciliacionSTP.Conciliacion;
            this.Estado = ConciliacionSTP.Estado;
            this.Diferencia = ConciliacionSTP.Diferencia;

        }
    }
}
