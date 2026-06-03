using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels
{
    public class IndicadoresCreditoVM
    {
        public int CantidadCreditos { get; set; }
        public int CantidadCreditosATiempo { get; set; }
        public int CantidadCreditosConRetraso { get; set; }
        public int CantidadCreditosConTerminadoNormal { get; set; }
        public int CantidadCreditosConTerminadoFraude { get; set; }
        public int CantidadCreditosConTerminadoCancelado { get; set; }
        public int CantidadCreditosConTerminadoDevolucion { get; set; }
        public int CantidadCreditosProductosVendidos { get; set; }
        public decimal? TotalProductoVendido { get; set; }
        public decimal? TotalPagoInicial { get; set; }
        public decimal? TotalPagoEnganche { get; set; }
        public decimal? TotalPagoComisiones { get; set; }
        public decimal? TotalPagoDiferencial { get; set; }
        public decimal TotalCreditoAutorizado { get; set; }
        public decimal TotalCapitalOtorgado { get; set; }
        public decimal TotalCapitalPagado { get; set; }
        public decimal? CapitalPendienteAtiempo { get; set; }
        public decimal? CapitalPendienteConRetraso { get; set; }
        public decimal? CapitalPendienteConTerminadoFraude { get; set; }
        public decimal? CapitalPendienteConTerminadoCancelacion { get; set; }
        public decimal? CapitalPendienteConTerminadoDevolucion { get; set; }
        public decimal? TotalInteresesEsperado { get; set; }
        public decimal? TotalInteresesPagados { get; set; }
        public decimal? InteresesPendientesCreditoATiempo { get; set; }
        public decimal? InteresesPendientesCreditoConRetraso { get; set; }
        public decimal? InteresesPendientesCreditoConFraude { get; set; }
        public decimal? InteresesPendientesCreditoCancelado { get; set; }
        public decimal? InteresesPendientesCreditoDevolucion { get; set; }


        /// propiedades reporte
        public decimal? TotalExigible { get; set; }
        public decimal? SemanalidadesRecabadas { get; set; }
        public decimal? CreditosNoRecuperables { get; set; }
        public decimal? SemanalidadesCreditosAtrasados { get; set; }
        public decimal? SemanalidadesCreditosVigentes { get; set; }
        public decimal? TotalIngresoEstimado { get; set; }
        public decimal? Ideal { get; set; }
        public decimal? CreditosNoRecuperables2 { get; set; }
        public decimal? PercentageDeNoPago { get; set; }
        public decimal? ConCreditosRecuperablesySemanalidadesAtrasadas { get; set; }
        public decimal? PercentageDeNoPago2 { get; set; }

        public int Mes { get; set; }

        public DateTime Month { get; set; }

        public IndicadoresCreditoVM()
        {

        }

        public IndicadoresCreditoVM(IndicadoresCreditoVM a)
        {
            this.CantidadCreditos = a.CantidadCreditos;
            this.CantidadCreditosATiempo = a.CantidadCreditosATiempo;
            this.CantidadCreditosConRetraso = a.CantidadCreditosConRetraso;
            this.CantidadCreditosConTerminadoNormal = a.CantidadCreditosConTerminadoNormal;
            this.CantidadCreditosConTerminadoFraude = a.CantidadCreditosConTerminadoFraude;
            this.CantidadCreditosConTerminadoCancelado = a.CantidadCreditosConTerminadoCancelado;
            this.CantidadCreditosConTerminadoDevolucion = a.CantidadCreditosConTerminadoDevolucion;
            this.CantidadCreditosProductosVendidos = a.CantidadCreditosProductosVendidos;
            this.TotalProductoVendido = a.TotalProductoVendido;
            this.TotalPagoEnganche = a.TotalPagoEnganche;
            this.TotalPagoComisiones = a.TotalPagoComisiones;
            this.TotalPagoDiferencial = a.TotalPagoDiferencial;
            this.TotalCreditoAutorizado = a.TotalCreditoAutorizado;
            this.TotalCapitalOtorgado = a.TotalCapitalOtorgado;
            this.TotalCapitalPagado = a.TotalCapitalPagado;
            this.CapitalPendienteAtiempo = a.CapitalPendienteAtiempo;
            this.CapitalPendienteConRetraso = a.CapitalPendienteConRetraso;
            this.CapitalPendienteConTerminadoFraude = a.CapitalPendienteConTerminadoFraude;
            this.CapitalPendienteConTerminadoCancelacion = a.CapitalPendienteConTerminadoCancelacion;
            this.CapitalPendienteConTerminadoDevolucion = a.CapitalPendienteConTerminadoDevolucion;
            this.TotalInteresesEsperado = a.TotalInteresesEsperado;
            this.TotalInteresesPagados = a.TotalInteresesPagados;
            this.InteresesPendientesCreditoATiempo = a.InteresesPendientesCreditoATiempo;
            this.InteresesPendientesCreditoConRetraso = a.InteresesPendientesCreditoConRetraso;

            this.InteresesPendientesCreditoConFraude = a.InteresesPendientesCreditoConFraude;
            this.InteresesPendientesCreditoCancelado = a.InteresesPendientesCreditoCancelado;
            this.InteresesPendientesCreditoDevolucion = a.InteresesPendientesCreditoDevolucion;
            this.TotalPagoInicial = a.TotalPagoInicial;


            this.TotalExigible = TotalCapitalOtorgado + TotalInteresesEsperado;
            this.SemanalidadesRecabadas = a.TotalCapitalPagado + TotalInteresesPagados;
            this.CreditosNoRecuperables = a.CapitalPendienteConTerminadoFraude + a.CapitalPendienteConTerminadoCancelacion
                                        + a.CapitalPendienteConTerminadoDevolucion + a.InteresesPendientesCreditoConFraude + a.InteresesPendientesCreditoCancelado
                                        + a.InteresesPendientesCreditoDevolucion;
            this.SemanalidadesCreditosAtrasados = a.CapitalPendienteConRetraso + a.InteresesPendientesCreditoConRetraso;
            this.SemanalidadesCreditosVigentes = a.CapitalPendienteAtiempo + a.InteresesPendientesCreditoATiempo;
            this.TotalIngresoEstimado = a.TotalCapitalPagado + a.CapitalPendienteAtiempo + a.CapitalPendienteConRetraso +
                                       a.CapitalPendienteConTerminadoFraude + a.CapitalPendienteConTerminadoCancelacion + a.CapitalPendienteConTerminadoDevolucion +
                                       a.TotalInteresesPagados +
                                       a.InteresesPendientesCreditoATiempo +
                                       a.InteresesPendientesCreditoConRetraso +
                                       a.InteresesPendientesCreditoConFraude +
                                       a.InteresesPendientesCreditoCancelado +
                                       a.InteresesPendientesCreditoDevolucion;

            this.Ideal = a.TotalInteresesPagados +
                       a.InteresesPendientesCreditoATiempo +
                       a.InteresesPendientesCreditoConRetraso +
                       a.InteresesPendientesCreditoConFraude;

            this.CreditosNoRecuperables = a.TotalInteresesPagados +
                                          a.InteresesPendientesCreditoATiempo +
                                          a.InteresesPendientesCreditoConRetraso;

            this.PercentageDeNoPago = (a.InteresesPendientesCreditoConRetraso + a.InteresesPendientesCreditoConFraude +
                                       a.InteresesPendientesCreditoCancelado + a.InteresesPendientesCreditoDevolucion) / a.TotalInteresesEsperado;


            this.ConCreditosRecuperablesySemanalidadesAtrasadas = a.TotalInteresesPagados + a.InteresesPendientesCreditoATiempo +
                                                                 a.InteresesPendientesCreditoConRetraso;

            this.PercentageDeNoPago2 = (a.InteresesPendientesCreditoATiempo + a.InteresesPendientesCreditoConRetraso) / a.TotalInteresesEsperado;



            this.Month = new DateTime(DateTime.Now.Year, a.Mes, 1);

        }
    }
}
