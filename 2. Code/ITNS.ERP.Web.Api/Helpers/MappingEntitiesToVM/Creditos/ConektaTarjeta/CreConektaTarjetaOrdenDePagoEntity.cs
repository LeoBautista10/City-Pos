using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.ConektaTarjeta;
using ITNS.ERP.Web.Api.ViewModels.Creditos.ConektaV2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos.ConektaTarjeta
{
    public static class CreConektaTarjetaOrdenDePagoEntity
    {
        public static void EditOrdenDePagoTarjeta(this Cre_ConektaTarjetaOrdenDePago OrdenPago, ReponseWebHookCKVM ResponseOrder,
            int CreditoId, int UserId, bool Paid, ConektaEstatusOrdenPagoTarjeta Estatus)
        {
            OrdenPago.NumeroOrden = OrdenPago.NumeroOrden;
            OrdenPago.CheckoutId = OrdenPago.CheckoutId;
            OrdenPago.Monto = OrdenPago.Monto;
            OrdenPago.CreditoId_FK = OrdenPago.CreditoId_FK;
            OrdenPago.FechaVencim = OrdenPago.FechaVencim;

            OrdenPago.Estatus = Estatus;

            if (Paid)
            {
                OrdenPago.Estatus = ConektaEstatusOrdenPagoTarjeta.Pagada;
                OrdenPago.NombreTarjeta = ResponseOrder.data.Object.Charges.Data.FirstOrDefault().Payment_Method.name;
                OrdenPago.FechaAplicacion = DateTime.Now;
                OrdenPago.MesExpiracionTarjeta = ResponseOrder.data.Object.Charges.Data.FirstOrDefault().Payment_Method.exp_month;
                OrdenPago.AnioExpiracionTarjeta = ResponseOrder.data.Object.Charges.Data.FirstOrDefault().Payment_Method.exp_year;
                OrdenPago.UltimosDigitosTarjeta = ResponseOrder.data.Object.Charges.Data.FirstOrDefault().Payment_Method.last4;
            }


            OrdenPago.Modified_User = UserId;
            OrdenPago.Modified_Date = DateTime.Now;

        }

        public static void EditOrdenDePagoTarjetaToken(this Cre_ConektaTarjetaOrdenDePago OrdenPago, ReponseWebHookCKVM ResponseOrder,
         int CreditoId, int UserId, bool Paid, ConektaEstatusOrdenPagoTarjeta Estatus)
        {
            OrdenPago.NumeroOrden = OrdenPago.NumeroOrden;
            OrdenPago.Monto = OrdenPago.Monto;
            OrdenPago.CreditoId_FK = OrdenPago.CreditoId_FK;

            OrdenPago.Estatus = Estatus;
            OrdenPago.FechaAplicacion = DateTime.Now;


            OrdenPago.Modified_User = UserId;
            OrdenPago.Modified_Date = DateTime.Now;

        }
        public static void EditOrdenDePagoEfectivo(this Cre_ConektaTarjetaOrdenDePago OrdenPago, ReponseWebHookCKVM ResponseOrder,
                int CreditoId, int UserId, bool Paid, ConektaEstatusOrdenPagoTarjeta Estatus)
        {
            OrdenPago.NumeroOrden = OrdenPago.NumeroOrden;
            OrdenPago.CheckoutId = OrdenPago.CheckoutId;
            OrdenPago.Monto = OrdenPago.Monto;
            OrdenPago.CreditoId_FK = OrdenPago.CreditoId_FK;
            OrdenPago.FechaVencim = OrdenPago.FechaVencim;

            OrdenPago.Estatus = Estatus;

            if (Paid)
            {
                OrdenPago.Estatus = ConektaEstatusOrdenPagoTarjeta.Pagada;
                OrdenPago.FechaAplicacion = DateTime.Now;
            }

            OrdenPago.Modified_User = UserId;
            OrdenPago.Modified_Date = DateTime.Now;

        }
    }

}