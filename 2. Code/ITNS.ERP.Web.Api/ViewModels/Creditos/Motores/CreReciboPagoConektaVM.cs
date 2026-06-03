using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Creditos.Motores
{
    public class CreReciboPagoConektaVM
    {
        public string NumCredito { get; set; }
        public string NombreCliente { get; set; }
        public string NumReferencia { get; set; }
        public string MontoPagar { get; set; }
        public string FechaVencimiento { get; set; }
        public string respPDF { get; set; }
        public string respPDF_FULL { get; set; }
    }
}