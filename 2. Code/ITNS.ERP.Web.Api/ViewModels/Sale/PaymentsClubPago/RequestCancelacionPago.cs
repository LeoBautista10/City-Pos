using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale.PaymentsClubPago
{
    public class RequestCancelacionPago: RequestPagoReferencia
    {
        public string Autorizacion { get; set; }

        public RequestCancelacionPago() { }

    }
}