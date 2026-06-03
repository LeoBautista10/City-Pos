using ITNS.ERP.Data;
using ITNS.ERP.Services.Credit.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IIndicadoresCreditos
    {
        List<IndicadoresCreditoVM> GetIndicadoresCredito(DateTime fechaInicio, DateTime fechaFin);
    }
    public class IndicadoresCreditosService: IIndicadoresCreditos
    {
        public List<IndicadoresCreditoVM> GetIndicadoresCredito(DateTime fechaInicio, DateTime fechaFin)
        {
            List<IndicadoresCreditoVM> indicadoresCredito = new List<IndicadoresCreditoVM>();

            using (ERPContext _context = new ERPContext())
            {
                indicadoresCredito = _context.CreCredito
                                            .Where(e => e.FechaActivacionCredito.Value.Month >= fechaInicio.Month && e.FechaActivacionCredito.Value.Month <= fechaFin.Month)
                                            .GroupBy(e => new { e.FechaActivacionCredito.Value.Year, e.FechaActivacionCredito.Value.Month })
                                            .Select(g => new IndicadoresCreditoVM
                                            {
                                                Mes = g.Key.Month,
                                                CantidadCreditos = g.Count(),
                                                CantidadCreditosATiempo = g.Count(x => x.Estatus == Model.EstatusCredito.ActivoEnTiempo),
                                                CantidadCreditosConRetraso = g.Count(x => x.Estatus == Model.EstatusCredito.ActivoRetraso),
                                                CantidadCreditosConTerminadoNormal = g.Count(x => x.Estatus == Model.EstatusCredito.TerminadoCorrecto),
                                                CantidadCreditosConTerminadoFraude = g.Count(x => x.Estatus == Model.EstatusCredito.TerminadoFraude),
                                                CantidadCreditosConTerminadoCancelado = g.Count(x => x.Estatus == Model.EstatusCredito.TerminadoCancelado),
                                                CantidadCreditosConTerminadoDevolucion = g.Count(x => x.Estatus == Model.EstatusCredito.TerminadoDevolucion),
                                                CantidadCreditosProductosVendidos = g.Count(),
                                                TotalProductoVendido = g.Sum(x => x.Dispositivos.Sum(e => e.CostoOriginal)),
                                                TotalPagoInicial = g.Sum(x => x.MontoPagoInicial),
                                                TotalPagoEnganche = g.Sum(x => x.MontoPagoEnganche),
                                                TotalPagoComisiones = g.Sum(x => x.MontoPagoComisiones),
                                                TotalPagoDiferencial = g.Sum(x => x.MontoPagoDiferencial),
                                                TotalCreditoAutorizado = g.Sum(x => x.MontoPreAutorizado),
                                                TotalCapitalOtorgado = g.Sum(x => x.TotalCapital),
                                                TotalCapitalPagado = g.Sum(x => x.CapitalPagado),
                                                CapitalPendienteAtiempo = g.Where(x => x.Estatus == Model.EstatusCredito.ActivoEnTiempo).Sum(e => (decimal?)(e.TotalCapital - e.CapitalPagado)) ?? 0.00m,
                                                CapitalPendienteConRetraso = g.Where(x => x.Estatus == Model.EstatusCredito.ActivoRetraso).Sum(e => (decimal?)(e.TotalCapital - e.CapitalPagado)) ?? 0.00m,
                                                CapitalPendienteConTerminadoFraude = g.Where(x => x.Estatus == Model.EstatusCredito.TerminadoFraude).Sum(e => (decimal?)(e.TotalCapital - e.CapitalPagado)) ?? 0.00m,
                                                CapitalPendienteConTerminadoCancelacion = g.Where(x => x.Estatus == Model.EstatusCredito.TerminadoCancelado).Sum(e => (decimal?)(e.TotalCapital - e.CapitalPagado)) ?? 0.00m,
                                                CapitalPendienteConTerminadoDevolucion = g.Where(x => x.Estatus == Model.EstatusCredito.TerminadoDevolucion).Sum(e => (decimal?)(e.TotalCapital - e.CapitalPagado)) ?? 0.00m,
                                                TotalInteresesEsperado = g.Where(x => x.Estatus == Model.EstatusCredito.ActivoEnTiempo || x.Estatus == Model.EstatusCredito.ActivoRetraso || x.Estatus == Model.EstatusCredito.TerminadoCorrecto || x.Estatus == Model.EstatusCredito.TerminadoFraude || x.Estatus == Model.EstatusCredito.TerminadoCancelado || x.Estatus == Model.EstatusCredito.TerminadoDevolucion).Sum(e => (decimal?)e.TotalIntereses) ?? 0.00m,
                                                TotalInteresesPagados = g.Where(x => x.Estatus == Model.EstatusCredito.ActivoEnTiempo || x.Estatus == Model.EstatusCredito.ActivoRetraso || x.Estatus == Model.EstatusCredito.TerminadoCorrecto || x.Estatus == Model.EstatusCredito.TerminadoFraude || x.Estatus == Model.EstatusCredito.TerminadoCancelado || x.Estatus == Model.EstatusCredito.TerminadoDevolucion).Sum(e => (decimal?)e.InteresPagado) ?? 0.00m,
                                                InteresesPendientesCreditoATiempo = g.Where(x => x.Estatus == Model.EstatusCredito.ActivoEnTiempo).Sum(e => (decimal?)(e.TotalIntereses - e.InteresPagado)) ?? 0.00m,
                                                InteresesPendientesCreditoConRetraso = g.Where(x => x.Estatus == Model.EstatusCredito.ActivoRetraso).Sum(e => (decimal?)(e.TotalIntereses - e.InteresPagado)) ?? 0.00m,
                                                InteresesPendientesCreditoConFraude = g.Where(x => x.Estatus == Model.EstatusCredito.TerminadoFraude).Sum(e => (decimal?)(e.TotalIntereses - e.InteresPagado)) ?? 0.00m,
                                                InteresesPendientesCreditoCancelado = g.Where(x => x.Estatus == Model.EstatusCredito.TerminadoCancelado).Sum(e => (decimal?)(e.TotalIntereses - e.InteresPagado)) ?? 0.00m,
                                                InteresesPendientesCreditoDevolucion = g.Where(x => x.Estatus == Model.EstatusCredito.TerminadoDevolucion).Sum(e => (decimal?)(e.TotalIntereses - e.InteresPagado)) ?? 0.00m

                                            }).ToList();

                //indicadoresCredito.CantidadCreditos = _context.CreCredito.Count(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin);
                //indicadoresCredito.CantidadCreditosATiempo = _context.CreCredito.Count(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin && e.Estatus == Model.EstatusCredito.ActivoEnTiempo);
                //indicadoresCredito.CantidadCreditosConRetraso = _context.CreCredito.Count(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin && e.Estatus == Model.EstatusCredito.ActivoRetraso);
                //indicadoresCredito.CantidadCreditosConTerminadoNormal = _context.CreCredito.Count(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin && e.Estatus == Model.EstatusCredito.TerminadoCorrecto);
                //indicadoresCredito.CantidadCreditosConTerminadoFraude = _context.CreCredito.Count(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin && e.Estatus == Model.EstatusCredito.TerminadoFraude); -
                //indicadoresCredito.CantidadCreditosConTerminadoCancelado = _context.CreCredito.Count(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin && e.Estatus == Model.EstatusCredito.TerminadoCancelado); --
                //indicadoresCredito.CantidadCreditosConTerminadoDevolucion = _context.CreCredito.Count(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin && e.Estatus == Model.EstatusCredito.TerminadoDevolucion);
                //indicadoresCredito.CantidadCreditosProductosVendidos = indicadoresCredito.CantidadCreditos;
                //indicadoresCredito.TotalProductoVendido = _context.CreDispositivo.Where(e => e.Credito.FechaActivacionCredito >= fechaInicio && e.Credito.FechaActivacionCredito <= fechaFin).Sum(e => (decimal?)e.CostoOriginal) ?? 0.00m;
                //indicadoresCredito.TotalPagoInicial = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin).Sum(e => e.MontoPagoInicial);
                //indicadoresCredito.TotalPagoEnganche = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin).Sum(e => e.MontoPagoEnganche);
                //indicadoresCredito.TotalPagoComisiones = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin).Sum(e => e.MontoPagoComisiones);--
                //indicadoresCredito.TotalPagoDiferencial = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin).Sum(e => e.MontoPagoDiferencial);
                //indicadoresCredito.TotalCreditoAutorizado = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin).Sum(e => e.MontoPreAutorizado);--
                //indicadoresCredito.TotalCapitalOtorgado = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin).Sum(e => e.TotalCapital);
                //indicadoresCredito.TotalCapitalPagado = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin).Sum(e => e.CapitalPagado);
                //indicadoresCredito.CapitalPendienteAtiempo = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin && e.Estatus == Model.EstatusCredito.ActivoEnTiempo).Sum(e => (decimal?)(e.TotalCapital - e.CapitalPagado)) ?? 0.00m;
                //indicadoresCredito.CapitalPendienteConRetraso = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin && e.Estatus == Model.EstatusCredito.ActivoRetraso).Sum(e => (decimal?)(e.TotalCapital - e.CapitalPagado)) ?? 0.00m;
                //indicadoresCredito.CapitalPendienteConTerminadoFraude = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin && e.Estatus == Model.EstatusCredito.TerminadoFraude).Sum(e => (decimal?)(e.TotalCapital - e.CapitalPagado)) ?? 0.00m;
                //indicadoresCredito.CapitalPendienteConTerminadoCancelacion = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin && e.Estatus == Model.EstatusCredito.TerminadoCancelado).Sum(e => (decimal?)(e.TotalCapital - e.CapitalPagado)) ?? 0.00m;
                //indicadoresCredito.CapitalPendienteConTerminadoDevolucion = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin && e.Estatus == Model.EstatusCredito.TerminadoDevolucion).Sum(e => (decimal?)(e.TotalCapital - e.CapitalPagado)) ?? 0.00m;
                //indicadoresCredito.TotalInteresesEsperado = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin && (e.Estatus == Model.EstatusCredito.ActivoEnTiempo || e.Estatus == Model.EstatusCredito.ActivoRetraso || e.Estatus == Model.EstatusCredito.TerminadoCorrecto || e.Estatus == Model.EstatusCredito.TerminadoFraude || e.Estatus == Model.EstatusCredito.TerminadoCancelado || e.Estatus == Model.EstatusCredito.TerminadoDevolucion)).Sum(e => (decimal?)e.TotalIntereses) ?? 0.00m;
                //indicadoresCredito.TotalInteresesPagados = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin && (e.Estatus == Model.EstatusCredito.ActivoEnTiempo || e.Estatus == Model.EstatusCredito.ActivoRetraso || e.Estatus == Model.EstatusCredito.TerminadoCorrecto || e.Estatus == Model.EstatusCredito.TerminadoFraude || e.Estatus == Model.EstatusCredito.TerminadoCancelado || e.Estatus == Model.EstatusCredito.TerminadoDevolucion)).Sum(e => (decimal?)e.InteresPagado) ?? 0.00m;
                //indicadoresCredito.InteresesPendientesCreditoATiempo = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin && e.Estatus == Model.EstatusCredito.ActivoEnTiempo).Sum(e => (decimal?)(e.TotalIntereses - e.InteresPagado)) ?? 0.00m;
                //indicadoresCredito.InteresesPendientesCreditoConRetraso = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin && e.Estatus == Model.EstatusCredito.ActivoRetraso).Sum(e => (decimal?)(e.TotalIntereses - e.InteresPagado)) ?? 0.00m;
                //indicadoresCredito.InteresesPendientesCreditoConFraude = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin && e.Estatus == Model.EstatusCredito.TerminadoFraude).Sum(e => (decimal?)(e.TotalIntereses - e.InteresPagado)) ?? 0.00m;
                //indicadoresCredito.InteresesPendientesCreditoCancelado = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin && e.Estatus == Model.EstatusCredito.TerminadoCancelado).Sum(e => (decimal?)(e.TotalIntereses - e.InteresPagado)) ?? 0.00m;
                //indicadoresCredito.InteresesPendientesCreditoDevolucion = _context.CreCredito.Where(e => e.FechaActivacionCredito >= fechaInicio && e.FechaActivacionCredito <= fechaFin && e.Estatus == Model.EstatusCredito.TerminadoDevolucion).Sum(e => (decimal?)(e.TotalIntereses - e.InteresPagado)) ?? 0.00m;

            }

            return indicadoresCredito;
        }
    }
}
