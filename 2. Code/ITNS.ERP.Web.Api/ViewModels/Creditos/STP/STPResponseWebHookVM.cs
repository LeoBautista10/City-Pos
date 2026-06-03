using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Creditos.STP
{
    public class STPResponseWebHookVM
    {
        public int? Id { get; set; }
        public long? FechaOperacion { get; set; }
        public long? InstitucionOrdenante { get; set; }
        public long? InstitucionBeneficiaria { get; set; }
        public string ClaveRastreo { get; set; }
        public decimal? Monto { get; set; }
        public string NombreOrdenante { get; set; }
        public long? TipoCuentaOrdenante { get; set; }
        public string CuentaOrdenante { get; set; }
        public string RfcCurpOrdenante { get; set; }
        public string NombreBeneficiario { get; set; }
        public long? TipoCuentaBeneficiario { get; set; }
        public string CuentaBeneficiario { get; set; }
        public string NombreBeneficiario2 { get; set; }
        public string TipoCuentaBeneficiario2 { get; set; }
        public string CuentaBeneficiario2 { get; set; }
        public string RfcCurpBeneficiario { get; set; }
        public string ConceptoPago { get; set; }
        public long? ReferenciaNumerica { get; set; }
        public string Empresa { get; set; }
        public long? TipoPago { get; set; }
        public string TsLiquidacion { get; set; }
        public string FolioCodi { get; set; }
    }
}