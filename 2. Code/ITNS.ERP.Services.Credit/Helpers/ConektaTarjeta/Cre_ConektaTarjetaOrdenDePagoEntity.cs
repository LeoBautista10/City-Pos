using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.ConektaTarjeta;
using ITNS.ERP.Services.Credit.ViewModels.ConektaTarjeta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.ConektaTarjeta
{
    public static class Cre_ConektaTarjetaOrdenDePagoEntity
    {
        public static void AddOrdenDePago(this Cre_ConektaTarjetaOrdenDePago OrdenPago, ResponseOrderPaymentCardVM ResponseOrder, int CreditoId, int UserId, bool Create)
        {
            OrdenPago.NumeroOrden = ResponseOrder.id;
            OrdenPago.CheckoutId = ResponseOrder.checkout.id;
            OrdenPago.Monto = ResponseOrder.Amount / 100m;
            OrdenPago.CreditoId_FK = CreditoId;
            OrdenPago.FechaVencim = Utilities.UnixTimeStampToDateTime(ResponseOrder.checkout.expires_at);
            if (Create)
            {
                OrdenPago.Estatus = ConektaEstatusOrdenPagoTarjeta.Activa;
                OrdenPago.Created_User = UserId;
                OrdenPago.Created_Date = DateTime.Now;
            }
            else
            {
                OrdenPago.Estatus = ConektaEstatusOrdenPagoTarjeta.Pagada;
                OrdenPago.Modified_User = UserId;
                OrdenPago.Modified_Date = DateTime.Now;
            }

        }
        public static void AddOrdenDePago(this Cre_ConektaTarjetaOrdenDePago OrdenPago, ResponseOrderPaymentCardTokenVM ResponseOrder, int CreditoId, int UserId, bool Create)
        {
            var MetodoPago = ResponseOrder.charges.data.FirstOrDefault().payment_method;
            OrdenPago.NumeroOrden = ResponseOrder.id;
            OrdenPago.Monto = ResponseOrder.Amount / 100m;
            OrdenPago.CreditoId_FK = CreditoId;

            OrdenPago.NombreTarjeta = MetodoPago.name;
            OrdenPago.MesExpiracionTarjeta = MetodoPago.exp_month;
            OrdenPago.AnioExpiracionTarjeta = MetodoPago.exp_year;
            OrdenPago.UltimosDigitosTarjeta = MetodoPago.last4;
            OrdenPago.TokenId = MetodoPago.token_id;

            if (Create)
            {
                OrdenPago.Estatus = ConektaEstatusOrdenPagoTarjeta.EnProcesoPago;
                OrdenPago.Created_User = UserId;
                OrdenPago.Created_Date = DateTime.Now;
            }
            else
            {
                OrdenPago.Estatus = ConektaEstatusOrdenPagoTarjeta.Pagada;
                OrdenPago.Modified_User = UserId;
                OrdenPago.Modified_Date = DateTime.Now;
            }

        }

    }
}
