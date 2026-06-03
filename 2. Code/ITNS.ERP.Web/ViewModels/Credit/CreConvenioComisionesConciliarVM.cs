using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreConvenioComisionesConciliarVM
    {
        public string FechaCreacion { get; set; }
        public int ConvenioId { get; set; }
        public string Convenio { get; set; }
        public int SocioId { get; set; }
        public string Socio { get; set; }
        public string Pago { get; set; }
        public string Cobro { get; set; }
        public string Balance { get; set; }
        public bool Conciliado { get; set; }
        public string FechaConciliacion { get; set; }
        public string UserAutorizaConciliacion { get; set; }
        public CreConvenioComisionesConciliarVM(){ }
    }
    public class CreConvenioComisionesConciliarChargeVM 
    {
        public int Id { get; set; }
        public string Comision { get; set; }
        public string Pago { get; set; }
        public string Cobro { get; set; }
    }
    public class CreConvenioComisionesConciliarChargeTotalVM
    {
        public string TotalPago { get; set; }
        public string TotalCobro { get; set; }
        public string Balance { get; set; }
        public bool RecepcionPago { get; set; }
        public string Convenio { get; set; }
        public string Socio { get; set; }
        public string FechaCreacion { get; set; }
        public List<CreConvenioComisionesConciliarChargeVM> Comisiones { get; set; }
        public CreConvenioComisionesConciliarChargeTotalVM(List<CreConvenioComisionTransacciones> Transacciones)
        {
            decimal totalPagoDecimal = Transacciones
                .Where(x => x.TipoEvento == Model.TipoEventoConvenioComisiones.PagoComision)
                .Sum(x => x.MontoOperado);

            decimal totalCobroDecimal = Transacciones
                .Where(x => x.TipoEvento == Model.TipoEventoConvenioComisiones.CobroServicio)
                .Sum(x => x.MontoOperado);

            decimal BalanceDecimal = totalCobroDecimal - totalPagoDecimal;

            TotalPago = totalPagoDecimal.ToString("C");
            TotalCobro = totalCobroDecimal.ToString("C");
            Balance = BalanceDecimal.ToString("C");

            Comisiones = Transacciones.Select(x =>
            {
                bool isComision = x.TipoEvento != Model.TipoEventoConvenioComisiones.CreditoTotal;

                return new CreConvenioComisionesConciliarChargeVM
                {
                    Id = x.Id,
                    Comision = isComision
                        ? $"{Resource.Commition}: {Utilities.GetDisplayName(x.TipoOperacion)}"
                        : $"{Resource.TotalCredit}: {Utilities.GetDisplayName(x.TipoOperacion)}",
                    Pago = (x.TipoEvento == Model.TipoEventoConvenioComisiones.PagoComision) ? x.MontoOperado.ToString("C") : "",
                    Cobro = (x.TipoEvento == Model.TipoEventoConvenioComisiones.CobroServicio) ? x.MontoOperado.ToString("C") : "",
                };
            }).ToList();

            RecepcionPago = BalanceDecimal >= 0;

            Convenio = Transacciones.FirstOrDefault().Cre_Convenio.Name;
            Socio = Transacciones.FirstOrDefault().Cre_Socio.Name;
            FechaCreacion = Transacciones.FirstOrDefault().Created_Date.ToString("dd 'de' MMMM 'de' yyyy", new CultureInfo("es-MX"));
        }
    }
    public class CreConvenioComisionesConciliarDTO
    {
        public DateTime FechaCreacion { get; set; }
        public int ConvenioId { get; set; }
        public string Convenio { get; set; }
        public int SocioId { get; set; }
        public string Socio { get; set; }
        public TipoEventoConvenioComisiones TipoEvento { get; set; }
        public decimal MontoOperado { get; set; }

        public string Pago { get; set; }
        public string Cobro { get; set; }
        public string Balance { get; set; }
        public bool Conciliado { get; set; }
        public DateTime? FechaConciliacion { get; set; }
        public string UserAutorizaName { get; set; }
        public string UserAutorizaLastName { get; set; }

        public CreConvenioComisionesConciliarDTO() { }
    }


}