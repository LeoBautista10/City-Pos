using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.ViewModels.Conekta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.Conekta
{
    public static class CreOrdenDePagoEntity
    {

        public static void AddOrdenDePago(this CreOrdenDePago OrdenPago, ResponseOrderPaymentVM ResponseOrder, int CreditoId, int UserId, bool Create)
        {
            OrdenPago.CanalPago = Cre_TransaccionesConekta.RecepcionCodigoPagoEfectivo;
            OrdenPago.NumeroOrden = ResponseOrder.Charges.Data.FirstOrDefault().order_id;
            OrdenPago.Referencia = ResponseOrder.Charges.Data.FirstOrDefault().payment_method.Reference;
            OrdenPago.Monto = ResponseOrder.Amount / 100m;
            OrdenPago.FechaVencim = UnixTimeStampToDateTime(ResponseOrder.Charges.Data.FirstOrDefault().payment_method.expires_at);
            OrdenPago.CreditoId_FK = CreditoId;
            OrdenPago.Estatus = EstatusOrdenPago.Activa;

            if (Create)
            {
                OrdenPago.Created_User = UserId;
                OrdenPago.Created_Date = DateTime.Now;
            }
            else
            {
                OrdenPago.Modified_User = UserId;
                OrdenPago.Modified_Date = DateTime.Now;
            }

        }
        public static void AddConektaTransaccionesWebHook(this Cre_ConektaTransacciones c, ResponseWebHookVM ResponseWebHook, int CreditoId, int UserId, Cre_TransaccionesConekta Type,bool Exitoso)
        {
            c.Fecha = UnixTimeStampToDateTime(ResponseWebHook.Created_At);
            c.Tipo = Type;
            c.Referencia1 = CreditoId.ToString();
            c.Referencia2 = ResponseWebHook.Data.Object.Charges.Data.FirstOrDefault().Order_Id;
            c.Referencia3 = UnixTimeStampToDateTime(ResponseWebHook.Data.Object.Charges.Data.FirstOrDefault().Payment_Method.Expires_At).ToString();
            c.Referencia4 = ResponseWebHook.Data.Object.Charges.Data.FirstOrDefault().Status;
            c.Exitoso = Exitoso;
            c.Created_User = UserId;
            c.Created_Date = DateTime.Now;
        }
        public static void AddConektaTransaccionesWebHookLinkPayment(this Cre_ConektaTransacciones c, ResponseLinkPaymentVM ResponseWebHook, int CreditoId, int UserId, Cre_TransaccionesConekta Type, bool Exitoso)
        {
            c.Fecha = DateTime.Now;
            c.Tipo = Type;
            c.Referencia1 = CreditoId.ToString();
            c.Referencia2 = ResponseWebHook.data.@object.order_id;
            c.Referencia3 = ResponseWebHook.data.@object.status;
            c.Referencia4 = null;
            c.Exitoso = Exitoso;
            c.Created_User = UserId;
            c.Created_Date = DateTime.Now;
        }

        static DateTime UnixTimeStampToDateTime(long unixTimeStamp)
        {
            DateTime unixBaseTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            return unixBaseTime.AddSeconds(unixTimeStamp).ToLocalTime();
        }
    }

}
