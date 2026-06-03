using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ReportsCredits
{
    public class RCreditsWareHouseVM
    {
        public int CreditoId { get; set; }
        public string FechaActivacionCredito { get; set; }
        public string NombreProducto { get; set; }
        public string TipoCredito { get; set; }
        public string NombreCliente { get; set; }
        public string MontoCredito { get; set; }
        public string MontoPendiente { get; set; }
        public string PagoInicial { get; set; }
        public string PagoSemanal { get; set; }
        public string SiguientePago { get; set; }
        public string Estatus { get; set; }
        public string NombreVendedor { get; set; }
        public string Equipo { get; set; }
        public string IMEI { get; set; }
        public string CURP { get; set; }
        public string TelefonoCliente { get; set; }
        public string CorreoCliente { get; set; }
        public RCreditsWareHouseVM() { }
        public RCreditsWareHouseVM(RCreditsWareHouseVM rcw)
        {
            this.CreditoId = rcw.CreditoId;
            this.FechaActivacionCredito = rcw.FechaActivacionCredito;
            this.NombreProducto = rcw.NombreProducto;
            this.TipoCredito = rcw.TipoCredito;
            this.NombreCliente = rcw.NombreCliente;
            this.MontoCredito = rcw.MontoCredito;
            this.MontoPendiente = rcw.MontoPendiente;
            this.PagoInicial = rcw.PagoInicial;
            this.PagoSemanal = rcw.PagoSemanal;
            this.SiguientePago = rcw.SiguientePago;
            this.Estatus = rcw.Estatus;
            this.NombreVendedor = rcw.NombreVendedor;
            this.Equipo = rcw.Equipo;
            this.IMEI = rcw.IMEI;
            this.CURP = rcw.CURP;
            this.TelefonoCliente = rcw.TelefonoCliente;
            this.CorreoCliente = rcw.CorreoCliente;
        }

    }
}
