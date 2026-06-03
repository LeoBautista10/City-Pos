using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Creditos.Motores
{

    #region Estado de cuenta 
    public class CreEstadoCuentaVM
    {
        public CreEstadoCuentaVM() { this.amortizaciones = new List<CreECAmortizacionesVM>(); }

        public string nombrCliente { get; set; }
        public decimal montoCredito { get; set; }
        public decimal pendientePago { get; set; }
        public DateTime fechaCredito { get; set; }
        public string numCredito { get; set; }
        public string banco { get; set; }
        public string clabe { get; set; }
        public string respPDF { get; set; }
        public string respPDF_FULL { get; set; }

        public List<CreECAmortizacionesVM> amortizaciones { get; set; }
    }
    public class CreECAmortizacionesVM
    {
        public CreECAmortizacionesVM() { }

        public int numPago { get; set; }
        public DateTime fechaVencimiento { get; set; }
        public decimal montoAPagar { get; set; }
        public string Estatus { get; set; }
        public bool Pendiente { get; set; }
        public DateTime fechaPago { get; set; }
        public decimal montoPagado { get; set; }
    }
    #endregion
}