using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale.PaymentsClubPago
{
    public class RequestPagoReferencia
    {
        public string Referencia { get; set; }
        public DateTime Fecha { get; set; }
        public int Monto { get; set; }
        public  string Transaccion { get; set; }

        public RequestPagoReferencia() { }

    }
}