using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale.PaymentsClubPago
{
    public class PagoReferenciaResponse: BaseResponse
    {
        public int Autorizacion { get; set; }
        public string Mensaje_sms { get; set; }
        public string Notificacion_sms { get; set; }
        public DateTime? Fecha { get; set; }

        public PagoReferenciaResponse(CodigosRespuesta Codigo, string Mensaje, int CodigoAutorizacion , int Transaccion, string Phone_customer=null, DateTime? Fecha=null)
        {
            this.Codigo = (int)Codigo;
            this.Mensaje = Mensaje;
            this.Autorizacion = CodigoAutorizacion;
            this.Transaccion = Transaccion;
            this.Mensaje_sms = Phone_customer;
            this.Notificacion_sms = Phone_customer;
            this.Fecha = Fecha;
        }
        public PagoReferenciaResponse()
        {

        }
    }
}