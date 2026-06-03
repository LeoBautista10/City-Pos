using ITNS.ERP.Localization;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit.Comisiones
{
    public class ReviewTransactionVM
    {
        public string Convenio { get; set; }
        public string Socio { get; set; }
        public string Fecha { get; set; }

        public int TotalTransacciones { get; set; }

        public decimal Total { get; set; }
        public decimal TotalVentas { get; set; }
        public decimal TotalPagos { get; set; }

        public bool TodasRevisadas =>
            TransaccionesRevision != null && TransaccionesRevision.All(x => x.Revisado);

        public List<ReviewTransactionsVM> TransaccionesRevision { get; set; }

        public ReviewTransactionVM(List<CreConvenioComisionTransacciones> Transacciones)
        {
            Convenio = Transacciones.FirstOrDefault().Cre_Convenio.Name;
            Socio = Transacciones.FirstOrDefault().Cre_Socio.Name;
            Fecha = Transacciones.FirstOrDefault().Created_Date.ToString("dd 'de' MMMM 'de' yyyy", new CultureInfo("es-MX"));
            Total = Transacciones.Sum(x=>x.MontoOperado);
            TotalTransacciones = Transacciones.Count();
            TotalVentas = Transacciones.Where(x=>x.TipoOperacion == Model.TipoOperacionConvenioComisiones.PorVentaEquipo).Sum(x => x.MontoOperado);
            TotalPagos = Transacciones.Where(x => x.TipoOperacion != Model.TipoOperacionConvenioComisiones.PorVentaEquipo).Sum(x => x.MontoOperado);

            TransaccionesRevision = Transacciones.Select(x =>
            {
                string CanalPago = !x.CanalPago.HasValue
                ? string.Empty
                : $" / {Utilities.GetDisplayName(x.CanalPago)}";
                return new ReviewTransactionsVM
                {

                    Id = x.Id,
                    Revisado = x.Revisado,
                    Transaccion = $"{Resource.TotalCredit} " +
                    $"{(x.TipoOperacion == Model.TipoOperacionConvenioComisiones.PorVentaEquipo ? Resource.Sale : Resource.Payment)}" +
                    $" : #{Resource.Credit}:{x.Cre_CreditoId_FK:D8} / {x.Cre_Credito.Cliente?.NombreCompleto} / " +
                    $"{x.Marca} / {x.Modelo} / {x.IMEI}{CanalPago}",
                    Monto = x.MontoOperado,
                };
            }).ToList();
        }
    }
    public class ReviewTransactionsVM
    {
        public int Id { get; set; }

        public bool Revisado { get; set; }
        public string Transaccion { get; set; }
        public decimal Monto { get; set; }
    }
}