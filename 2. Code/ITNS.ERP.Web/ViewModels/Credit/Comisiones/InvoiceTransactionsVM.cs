using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit.Comisiones
{
    public class InvoiceTransactionVM
    {
        public string Convenio { get; set; }
        public string Socio { get; set; }
        public string Fecha { get; set; }
        public int TotalTransacciones { get; set; }

        public decimal Total { get; set; }

        public decimal TotalVentas { get; set; }
        public decimal TotalPagos { get; set; }


        public List<InvoiceTransactionsVM> TransaccionesFacturacion { get; set; }

        public InvoiceTransactionVM(List<CreConvenioComisionTransacciones> Transacciones)
        {
            Convenio = Transacciones.FirstOrDefault().Cre_Convenio.Name;
            Socio = Transacciones.FirstOrDefault().Cre_Socio.Name;
            Fecha = Transacciones.FirstOrDefault().Created_Date.ToString("dd 'de' MMMM 'de' yyyy", new CultureInfo("es-MX"));
            Total = Transacciones.Sum(x => x.MontoOperado);
            TotalTransacciones = Transacciones.Count();
            TotalVentas = Transacciones.Where(x => x.TipoOperacion == Model.TipoOperacionConvenioComisiones.PorVentaEquipo).Sum(x => x.MontoOperado);
            TotalPagos = Transacciones.Where(x => x.TipoOperacion != Model.TipoOperacionConvenioComisiones.PorVentaEquipo).Sum(x => x.MontoOperado);
            TransaccionesFacturacion = Transacciones.Select(x =>
            {
                return new InvoiceTransactionsVM
                {
                    Id = x.Id,
                    CreditoId = x.Cre_CreditoId_FK.HasValue ? x.Cre_CreditoId_FK.Value.ToString("D8") : Resource.NA,
                    IdFactura = x.CreFacturacionSolicitud?.IdFactura,
                    UUID = x.CreFacturacionSolicitud?.UUID != null ? x.CreFacturacionSolicitud?.UUID : Resource.NA,
                    Folio = x.CreFacturacionSolicitud?.Folio != null ? x.CreFacturacionSolicitud?.Folio : Resource.NA,
                    NomDocumento = x.CreFacturacionSolicitud?.NombreDocumento != null ? x.CreFacturacionSolicitud?.NombreDocumento : Resource.NA,
                    Referencia = x.CanalPago.HasValue ? Utilities.GetDisplayName(x.CanalPago) : string.Empty,
                    TipoOperacion = x.TipoOperacion,
                    TipoFactura = x.CreFacturacionSolicitud?.TypeInvoice != null? x.CreFacturacionSolicitud?.TypeInvoice.Name : null,
                    Estatus = x.Cancelada
                    ? Utilities.GetDisplayName(CreFacturacionEstatus.Cancelado)
                    : x.CreFacturacionSolicitudId_FK.HasValue
                        ? Utilities.GetDisplayName(x.CreFacturacionSolicitud.Estatus)
                        : Resource.NotRequested2,
                    EstatusEnum = x.Cancelada? CreFacturacionEstatus.Cancelado: x.CreFacturacionSolicitud?.Estatus,
                    Transaccion = $"{Resource.TotalCredit}: {Utilities.GetDisplayName(x.TipoOperacion)}",
                    Monto = x.MontoOperado,
                };
            }).ToList();
        }
    }
    public class InvoiceTransactionsVM
    {
        public int Id { get; set; }
        public string CreditoId { get; set; }

        public string Estatus { get; set; }
        public string UUID { get; set; }
        public string Folio { get; set; }

        public string TipoFactura { get; set; }

        public TipoOperacionConvenioComisiones TipoOperacion { get; set; }


        public CreFacturacionEstatus? EstatusEnum { get; set; }

        public string Transaccion { get; set; }
        public decimal Monto { get; set; }
        public int? IdFactura { get; set; }
        public string NomDocumento { get; set; }
        public string Referencia { get; set; }

    }
}