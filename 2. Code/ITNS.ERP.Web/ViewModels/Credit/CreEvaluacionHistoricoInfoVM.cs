using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreEvaluacionHistoricoInfoVM
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int ClienteId_FK { get; set; }
        public string ClienteNombre { get; set; }
        public decimal Score { get; set; }
        public string RangoAsignado { get; set; }
        public decimal MontoCreditoPreAutorizado{ get; set; }
        public string ResultadoAprobacion { get; set; }
        public string CreditoId_FK { get; set; } = string.Empty;
        public string TipoScoring { get; set; } = string.Empty;
        public string ProductoCredito { get; set; } = string.Empty;
        public string RangoAsignadoValorMinimo { get; set; } = string.Empty;
        public string RangoAsignadoValorMaximo { get; set; } = string.Empty;
    }
}