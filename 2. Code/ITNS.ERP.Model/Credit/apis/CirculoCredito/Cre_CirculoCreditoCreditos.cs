using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.CirculoCredito
{
    public class Cre_CirculoCreditoCreditos :CommonTableTrackingWithId
    {
        public DateTime? FechaActualizacion { get; set; }
        public int? RegistroImpugnado { get; set; }
        public string NombreOtorgante { get; set; }
        public string CuentaActual { get; set; }
        public int? Cre_Cat_CC_TipoResponsabilidad_FK { get; set; }
        public virtual Cre_Cat_CirculoCreditoTipoResponsabilidad CC_TipoResponsabilidad { get; set; }

        public int? Cre_Cat_CC_TipoCuenta_FK { get; set; }
        public virtual Cre_Cat_CirculoCreditoTipoCuenta CC_TipoCuenta { get; set; }

        public int? Cre_Cat_CC_TipoCredito_FK { get; set; }
        public virtual Cre_Cat_CirculoCredito_TipoCredito CC_TipoCredito { get; set; }

        public int? Cre_Cat_CC_UnidadMonetaria_FK { get; set; }
        public virtual Cre_Cat_CirculoCreditoUnidadMonetaria CC_UnidadMonetaria { get; set; }

        public int? ValorActivoValuacion { get; set; }
        public int? NumeroPagos { get; set; }

        public int? Cre_Cat_CC_FrecuenciaPagos_FK { get; set; }
        public virtual Cre_Cat_CirculoCreditoFrecuenciaPagos CC_FrecuenciaPagos { get; set; }

        public decimal? MontoPagar { get; set; }
        public DateTime? FechaAperturaCuenta { get; set; }
        public DateTime? FechaUltimoPago { get; set; }
        public DateTime? FechaUltimaCompra { get; set; }
        public DateTime? FechaReporte { get; set; }
        public decimal? CreditoMaximo { get; set; }
        public decimal? SaldoActual { get; set; }
        public decimal? LimiteCredito { get; set; }
        public decimal? SaldoVencido { get; set; }
        public int? NumeroPagosVencidos { get; set; }
        public string PagoActual { get; set; }
        public string HistoricoPagos { get; set; }
        public int? TotalPagosReportados { get; set; }
        public int? PeorAtraso { get; set; }
        public DateTime? FechaPeorAtraso { get; set; }
        public decimal? SaldoVencidoPeorAtraso { get; set; }

        public int? Cre_Cat_CC_Can_FK { get; set; }
        public virtual Cre_CirculoCreditoCAN CC_CAN { get; set; }
        public int? Cre_Cat_CC_Prevencion_FK { get; set; }
        public virtual Cre_Cat_CirculoCreditoPrevencion CC_Prevencion { get; set; }

        public DateTime? FechaCierreCuenta { get; set; }

        public int? Cre_CirculoCredito_FK { get; set; }
        public virtual CreCirculoCredito CirculoCredito { get; set; }
        public Cre_CirculoCreditoCreditos() { }


    }
}
